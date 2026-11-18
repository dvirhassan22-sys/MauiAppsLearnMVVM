using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {
        public ICommand GoToAgeCalculatorCommand { get; }
        public ICommand GoToMathCalculatorCommand { get; }
        public ICommand GoToCurrencyCalculatorCommand { get; }

        public WelcomeViewModel()
        {
            Title = "Welcome";
            GoToAgeCalculatorCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//AgeCalculator"));

            GoToMathCalculatorCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//MathCalculator"));

            GoToCurrencyCalculatorCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//CurrencyCalculator"));
        }
    }
}
