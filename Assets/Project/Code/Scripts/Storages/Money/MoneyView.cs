using Storages.Currency;
using Zenject;

namespace Storages.Money
{
    public sealed class MoneyView : CurrencyBaseView
    {
        protected override CurrencyBaseData CurrencyBaseData { get; set; }

        [Inject]
        private void Construct(MoneyData moneyData)
        {
            CurrencyBaseData = moneyData;
        }
    }
}