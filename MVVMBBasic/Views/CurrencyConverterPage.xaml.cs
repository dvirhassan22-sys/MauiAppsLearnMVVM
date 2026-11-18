using ViewModels;

namespace Views
{
    public partial class CurrencyConverterPage : ContentPage
    {
        public CurrencyConverterPage() : this(new CurrencyConverterViewModel(new HttpClient()))
        {
        }

        public CurrencyConverterPage(CurrencyConverterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
