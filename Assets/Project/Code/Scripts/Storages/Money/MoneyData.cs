using JetBrains.Annotations;
using Storages.Currency;

namespace Storages.Money
{
    [UsedImplicitly]
    public sealed class MoneyData : CurrencyBaseData
    {
        protected override string PrefsKey => "Money";

        protected override void OnBeforeInitialized()
        {
            Amount = 1000;
        }
    }
}