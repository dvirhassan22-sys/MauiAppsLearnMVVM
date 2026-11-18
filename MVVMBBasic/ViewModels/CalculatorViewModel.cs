using System.Globalization;
using System.Windows.Input;

namespace ViewModels
{
    public class CalculatorViewModel : BaseViewModel
    {
        private string _number1 = string.Empty;
        private string _number2 = string.Empty;
        private string _result = "0";

        public string Number1
        {
            get => _number1;
            set
            {
                if (_number1 != value)
                {
                    _number1 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Number2
        {
            get => _number2;
            set
            {
                if (_number2 != value)
                {
                    _number2 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AddCommand { get; }
        public ICommand SubtractCommand { get; }
        public ICommand MultiplyCommand { get; }
        public ICommand DivideCommand { get; }

        public CalculatorViewModel()
        {
            Title = "מחשבון";
            AddCommand = new Command(() => Calculate("+"));
            SubtractCommand = new Command(() => Calculate("-"));
            MultiplyCommand = new Command(() => Calculate("*"));
            DivideCommand = new Command(() => Calculate("/"));
        }

        private async void Calculate(string operation)
        {
            if (!double.TryParse(Number1, NumberStyles.Float, CultureInfo.CurrentCulture, out double num1) ||
                !double.TryParse(Number2, NumberStyles.Float, CultureInfo.CurrentCulture, out double num2))
            {
                await ShowAlertAsync("קלט לא תקין",
                    "אנא הכנס מספרים תקינים בשתי התיבות.", "אישור");
                Result = "שגיאה";
                return;
            }

            double answer;

            switch (operation)
            {
                case "+":
                    answer = num1 + num2;
                    break;
                case "-":
                    answer = num1 - num2;
                    break;
                case "*":
                    answer = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        await ShowAlertAsync("שגיאה", "לא ניתן לחלק באפס!", "אישור");
                        Result = "שגיאה";
                        return;
                    }
                    answer = num1 / num2;
                    break;
                default:
                    return;
            }

            Result = answer.ToString(CultureInfo.CurrentCulture);
        }
    }
}
