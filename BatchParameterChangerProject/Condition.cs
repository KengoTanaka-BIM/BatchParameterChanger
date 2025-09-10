using System.ComponentModel;

namespace BatchParameterChanger
{
    public class Condition : INotifyPropertyChanged
    {
        private string targetParam;
        public string ParameterName
        {
            get => targetParam;
            set { targetParam = value; OnPropertyChanged("TargetParam"); }
        }

        private string operatorSymbol;
        public string Operator
        {
            get => operatorSymbol;
            set { operatorSymbol = value; OnPropertyChanged("Operator"); }
        }

        private string conditionValue;
        public string Value
        {
            get => conditionValue;
            set { conditionValue = value; OnPropertyChanged("ConditionValue"); }
        }

        private string targetChangeParam;
        public string TargetChangeParam
        {
            get => targetChangeParam;
            set { targetChangeParam = value; OnPropertyChanged("TargetChangeParam"); }
        }

        private string changeValue;
        public string ChangeValue
        {
            get => changeValue;
            set { changeValue = value; OnPropertyChanged("ChangeValue"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
