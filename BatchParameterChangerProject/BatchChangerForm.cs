using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BatchParameterChanger
{
    public partial class BatchChangerForm : System.Windows.Forms.Form
    {
        private Document _doc;

        public BatchChangerForm(Document doc)
        {
            InitializeComponent();
            _doc = doc;
            this.Load += new System.EventHandler(this.BatchChangerForm_Load);
        }

        private void BatchChangerForm_Load(object sender, EventArgs e)
        {
            // 選択要素からパラメータ名を取得
            UIDocument uidoc = new UIDocument(_doc);
            var selectedIds = uidoc.Selection.GetElementIds();

            var paramNames = new HashSet<string>();

            foreach (var id in selectedIds)
            {
                var elem = _doc.GetElement(id);
                foreach (Parameter p in elem.Parameters)
                {
                    if (!string.IsNullOrEmpty(p.Definition.Name))
                        paramNames.Add(p.Definition.Name);
                }
            }

            var comboCol = new DataGridViewComboBoxColumn();
            comboCol.HeaderText = "Parameter Name";
            comboCol.Name = "colParamName";
            comboCol.Width = 260;

            comboCol.Items.AddRange(paramNames.ToArray());

            // 既存列を削除して新しい列を挿入
            dgvParams.Columns.Remove("colParamName");
            dgvParams.Columns.Insert(0, comboCol);
        }
        private void dgvParams_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvParams.Columns[e.ColumnIndex].Name != "colNewValue") return;

            string input = e.FormattedValue.ToString();
            string paramName = dgvParams.Rows[e.RowIndex].Cells["colParamName"].Value?.ToString();
            if (string.IsNullOrEmpty(paramName)) return;

            UIDocument uidoc = new UIDocument(_doc);
            var selectedIds = uidoc.Selection.GetElementIds();

            StorageType storageType = StorageType.String;

            foreach (var id in selectedIds)
            {
                var param = _doc.GetElement(id).LookupParameter(paramName);
                if (param != null)
                {
                    storageType = param.StorageType;
                    break;
                }
            }

            bool isValid = true;

            switch (storageType)
            {
                case StorageType.String:
                    // 文字列は基本的にOK
                    break;
                case StorageType.Integer:
                    if (!int.TryParse(input, out _)) isValid = false;
                    break;
                case StorageType.Double:
                    if (!double.TryParse(input, out _)) isValid = false;
                    break;
                case StorageType.ElementId:
                    if (!int.TryParse(input, out _)) isValid = false;
                    break;
                default:
                    isValid = false;
                    break;
            }

            if (!isValid)
            {
                e.Cancel = true;
                MessageBox.Show($"入力値がパラメータ型({storageType})と一致しません: {input}");
            }
        }



        private void btnApply_Click(object sender, EventArgs e)
        {
            UIDocument uidoc = new UIDocument(_doc);
            var selectedIds = uidoc.Selection.GetElementIds();

            int changedCount = 0;
            int readOnlyCount = 0;
            int missingCount = 0;

            // 複数パラメータをDataGridViewから取得
            List<(string paramName, string newValue)> changes = new List<(string, string)>();
            foreach (DataGridViewRow row in dgvParams.Rows)
            {
                if (row.IsNewRow) continue;
                string pname = row.Cells[0].Value?.ToString();
                string pval = row.Cells[1].Value?.ToString();
                if (!string.IsNullOrEmpty(pname))
                    changes.Add((pname, pval));
            }

            bool perElementTransaction = chkPerElement.Checked;

            if (perElementTransaction)
            {
                foreach (var id in selectedIds)
                {
                    using (Transaction trans = new Transaction(_doc, $"Update Element {id.IntegerValue}"))
                    {
                        trans.Start();
                        ApplyChanges(_doc.GetElement(id), changes, ref changedCount, ref readOnlyCount, ref missingCount);
                        trans.Commit();
                    }
                }
            }
            else
            {
                using (Transaction trans = new Transaction(_doc, "Batch Update Parameters"))
                {
                    trans.Start();
                    foreach (var id in selectedIds)
                        ApplyChanges(_doc.GetElement(id), changes, ref changedCount, ref readOnlyCount, ref missingCount);
                    trans.Commit();
                }
            }

            MessageBox.Show($"変更完了: {changedCount} 件更新 / 読み取り専用 {readOnlyCount} 件 / 存在しない {missingCount} 件");
        }

        private void ApplyChanges(Element elem, List<(string paramName, string newValue)> changes,
                                  ref int changedCount, ref int readOnlyCount, ref int missingCount)
        {
            foreach (var (paramName, newValue) in changes)
            {
                var param = elem.LookupParameter(paramName);
                if (param == null) { missingCount++; continue; }
                if (param.IsReadOnly) { readOnlyCount++; continue; }

                try
                {
                    switch (param.StorageType)
                    {
                        case StorageType.String: param.Set(newValue); break;
                        case StorageType.Integer: if (int.TryParse(newValue, out int i)) param.Set(i); break;
                        case StorageType.Double:
                            if (double.TryParse(newValue, out double d))
                            {
                                param.Set(UnitUtils.ConvertToInternalUnits(d, param.GetUnitTypeId()));
                            }
                            break;
                        case StorageType.ElementId: if (int.TryParse(newValue, out int idVal)) param.Set(new ElementId(idVal)); break;
                    }
                    changedCount++;
                }
                catch { }
            }
        }

        private void cmbParamList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvParams_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkPerElement_CheckedChanged(object sender, EventArgs e)
        {

        }
    }　 
}
