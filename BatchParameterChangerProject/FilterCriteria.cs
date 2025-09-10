using Autodesk.Revit.DB;
using BatchParameterChanger;

namespace BatchParameterChanger
{
    public class FilterCriteria
    {
        public string ParamName { get; set; }
        public string Operator { get; set; } // ">", "<", "="
        public string Value { get; set; }

        public bool IsMatch(Element elem)
        {
            var param = elem.LookupParameter(ParamName);
            if (param == null) return false;

            string val = Utils.GetParameterValue(param);
            double dVal, dFilter;
            if (double.TryParse(val, out dVal) && double.TryParse(Value, out dFilter))
            {
                // OK: C# 7.3 対応
                switch (Operator)
                {
                    case ">":
                        return dVal > dFilter;
                    case "<":
                        return dVal < dFilter;
                    case "=":
                        return dVal == dFilter;
                    default:
                        return false;
                }

            }
            else
            {
                return Operator == "=" && val == Value;
            }
        }
    }
}
