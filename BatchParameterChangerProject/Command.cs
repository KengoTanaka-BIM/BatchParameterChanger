using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Windows;

namespace BatchParameterChanger
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        UIDocument uidoc = commandData.Application.ActiveUIDocument;
        Document doc = uidoc.Document;

        // WPF Window で条件入力
        ConditionWindow win = new ConditionWindow(doc);
        bool? result = win.ShowDialog();
        if (result != true) return Result.Cancelled;

        List<Condition> conditions = win.Conditions;

        // 対象要素を取得
        FilteredElementCollector collector = new FilteredElementCollector(doc)
            .OfCategory(BuiltInCategory.OST_PipeCurves)
            .WhereElementIsNotElementType();

        // 変更処理
        using (Transaction tx = new Transaction(doc, "条件付きパラメータ変更"))
        {
            tx.Start();
            foreach (var elem in collector)
            {
                foreach (var cond in conditions)
                {
                    Parameter param = elem.LookupParameter(cond.ParameterName);
                    if (param == null) continue;

                    bool match = false;

                    if (param.StorageType == StorageType.Double)
                    {
                        double value = param.AsDouble();
                        double target = double.Parse(cond.Value);
                        switch (cond.Operator)
                        {
                            case ">": if (value > target) match = true; break;
                            case "<": if (value < target) match = true; break;
                            case "=": if (Math.Abs(value - target) < 0.0001) match = true; break;
                        }
                        if (match) param.Set(target);
                    }

                    if (param.StorageType == StorageType.String)
                    {
                        string value = param.AsString();
                        if (cond.Operator == "=" && value == cond.Value)
                            param.Set(cond.Value);
                    }
                }
            }
            tx.Commit();
        }

        TaskDialog.Show("完了", "条件付きパラメータ変更が完了しました。");
        return Result.Succeeded;
    }


}
}
