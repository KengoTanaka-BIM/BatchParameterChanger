using System.Collections.Generic;
using System.Windows;
using Autodesk.Revit.DB;

namespace BatchParameterChanger
{
    public partial class ConditionWindow : Window
    {
        private Document _doc;
        public List<Condition> Conditions { get; set; } = new List<Condition>(); // 条件リスト

        public ConditionWindow(Document doc)
        {
            InitializeComponent();
            _doc = doc;

            // サンプルデータを入れて表示してみる
            Conditions.Add(new Condition { ParameterName = "Length", Operator = ">", Value = "1000" });
            Conditions.Add(new Condition { ParameterName = "Diameter", Operator = "=", Value = "500" });

            ConditionDataGrid.ItemsSource = Conditions; // DataGrid にバインド
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // OKボタン押されたらウィンドウを閉じる
            this.DialogResult = true;
            this.Close();
        }
    }
}
