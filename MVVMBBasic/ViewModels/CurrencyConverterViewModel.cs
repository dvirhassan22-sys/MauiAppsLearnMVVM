using System.Globalization;
using System.Net.Http.Json;
using System.Windows.Input;

namespace ViewModels
{
    /// <summary>
    /// ViewModel להמרת מטבעות. שערי החליפין נטענים בזמן אמת משירות Frankfurter.
    /// </summary>
    public class CurrencyConverterViewModel : BaseViewModel
    {
        private readonly HttpClient _httpClient;
        private string _amount = "1";
        private string _fromCurrency = "שקל (ILS)";
        private string _toCurrency = "דולר (USD)";
        private string _result = "הזן סכום ולחץ על המר";
        private string _rateInfo = "שערי החליפין מתעדכנים דרך האינטרנט";

        private static readonly Dictionary<string, string> CurrencyCodes = new()
        {
            ["שקל (ILS)"] = "ILS",
            ["דולר (USD)"] = "USD",
            ["אירו (EUR)"] = "EUR"
        };

        public IReadOnlyList<string> Currencies { get; } =
            new[] { "שקל (ILS)", "דולר (USD)", "אירו (EUR)" };

        public string Amount
        {
            get => _amount;
            set { if (_amount != value) { _amount = value; OnPropertyChanged(); } }
        }

        public string FromCurrency
        {
            get => _fromCurrency;
            set { if (_fromCurrency != value) { _fromCurrency = value; OnPropertyChanged(); } }
        }

        public string ToCurrency
        {
            get => _toCurrency;
            set { if (_toCurrency != value) { _toCurrency = value; OnPropertyChanged(); } }
        }

        public string Result
        {
            get => _result;
            set { if (_result != value) { _result = value; OnPropertyChanged(); } }
        }

        public string RateInfo
        {
            get => _rateInfo;
            set { if (_rateInfo != value) { _rateInfo = value; OnPropertyChanged(); } }
        }

        public ICommand ConvertCommand { get; }
        public ICommand SwapCurrenciesCommand { get; }

        public CurrencyConverterViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
            Title = "מחשבון מטבעות";
            ConvertCommand = new Command(async () => await ConvertAsync());
            SwapCurrenciesCommand = new Command(() =>
            {
                (FromCurrency, ToCurrency) = (ToCurrency, FromCurrency);
            });
        }

        private async Task ConvertAsync()
        {
            if (!double.TryParse(Amount, NumberStyles.Float, CultureInfo.CurrentCulture, out double amount) ||
                amount < 0 || double.IsNaN(amount) || double.IsInfinity(amount))
            {
                Result = "נא להזין סכום תקין";
                return;
            }

            string fromCode = CurrencyCodes[FromCurrency];
            string toCode = CurrencyCodes[ToCurrency];

            if (fromCode == toCode)
            {
                Result = $"{amount:N2} {toCode}";
                RateInfo = "בחרת באותו מטבע – לא נדרשת המרה";
                return;
            }

            try
            {
                IsLoading = true;
                Result = "מחשב...";

                // Frankfurter מחזיר את שערי USD ו-EUR ביחס לשקל.
                var response = await _httpClient.GetFromJsonAsync<ExchangeRatesResponse>(
                    "https://api.frankfurter.dev/v1/latest?base=ILS&symbols=USD,EUR");

                if (response?.Rates == null ||
                    !response.Rates.TryGetValue("USD", out double usdRate) ||
                    !response.Rates.TryGetValue("EUR", out double eurRate))
                {
                    throw new InvalidOperationException("לא התקבלו שערי חליפין תקינים.");
                }

                var rates = new Dictionary<string, double>
                {
                    ["ILS"] = 1,
                    ["USD"] = usdRate,
                    ["EUR"] = eurRate
                };

                double result = amount / rates[fromCode] * rates[toCode];
                Result = $"{result:N2} {toCode}";
                RateInfo = $"שערים נכון לתאריך {response.Date} (לפי שירות Frankfurter)";
            }
            catch (Exception)
            {
                Result = "לא ניתן לבצע המרה כרגע";
                RateInfo = "בדוק חיבור לאינטרנט ונסה שוב";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private sealed class ExchangeRatesResponse
        {
            public string Date { get; set; } = string.Empty;
            public Dictionary<string, double> Rates { get; set; } = new();
        }
    }
}
