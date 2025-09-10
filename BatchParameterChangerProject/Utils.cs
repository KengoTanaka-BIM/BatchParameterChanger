using Autodesk.Revit.DB;

namespace BatchParameterChanger
{
    public static class Utils
    {
        public static string GetParameterValue(Parameter param)
        {
            switch (param.StorageType)
            {
                case StorageType.String: return param.AsString();
                case StorageType.Double: return param.AsDouble().ToString();
                case StorageType.Integer: return param.AsInteger().ToString();
                case StorageType.ElementId: return param.AsElementId().Value.ToString();
                default: return "";
            }
        }

        public static void SetParameterValue(Parameter param, string value)
        {
            switch (param.StorageType)
            {
                case StorageType.String: param.Set(value); break;
                case StorageType.Double: if (double.TryParse(value, out double d)) param.Set(d); break;
                case StorageType.Integer: if (int.TryParse(value, out int i)) param.Set(i); break;
                case StorageType.ElementId: if (int.TryParse(value, out int eId)) param.Set(new ElementId(eId)); break;
            }
        }
    }
}
