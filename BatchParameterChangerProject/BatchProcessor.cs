using Autodesk.Revit.DB;
using BatchParameterChanger;
using System.Collections.Generic;
using System.Text;

namespace BatchParameterChanger
{
    public class BatchProcessor
    {
        private Document _doc;
        public StringBuilder ChangeLog { get; private set; } = new StringBuilder();

        public BatchProcessor(Document doc) { _doc = doc; }

        public void Process(List<Element> elements, List<FilterCriteria> filters, string targetParam, string newValue)
        {
            using (Transaction trans = new Transaction(_doc, "Batch Parameter Update"))
            {
                trans.Start();

                foreach (var elem in elements)
                {
                    bool match = true;
                    foreach (var filter in filters)
                        if (!filter.IsMatch(elem)) { match = false; break; }

                    if (!match) continue;

                    var param = elem.LookupParameter(targetParam);
                    if (param == null || param.IsReadOnly) continue;

                    string oldValue = Utils.GetParameterValue(param);
                    Utils.SetParameterValue(param, newValue);
                    ChangeLog.AppendLine($"ElementId: {elem.Id} | {targetParam} | {oldValue} → {newValue}");
                }

                trans.Commit();
            }
        }
    }
}
