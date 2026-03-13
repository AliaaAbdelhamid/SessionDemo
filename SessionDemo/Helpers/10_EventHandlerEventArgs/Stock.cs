using System;

namespace CSharpDelegatesEventsDemo.Helpers._10_EventHandlerEventArgs
{
    public class StockPriceChangedEventArgs : EventArgs
    {
        public string Symbol { get; }
        public decimal OldPrice { get; }
        public decimal NewPrice { get; }
        public decimal Change => NewPrice - OldPrice;
        public decimal ChangePercent => OldPrice != 0 ? (Change / OldPrice) * 100 : 0;

        public StockPriceChangedEventArgs(string symbol, decimal oldPrice, decimal newPrice)
        {
            Symbol = symbol;
            OldPrice = oldPrice;
            NewPrice = newPrice;
        }
    }

    public class Stock
    {
        public string Symbol { get; }
        private decimal _price;

        public decimal Price
        {
            get => _price;
            set
            {
                if (_price != value)
                {
                    decimal oldPrice = _price;
                    _price = value;
                    OnPriceChanged(new StockPriceChangedEventArgs(Symbol, oldPrice, value));
                }
            }
        }

        public event EventHandler<StockPriceChangedEventArgs> PriceChanged;

        public Stock(string symbol, decimal initialPrice)
        {
            Symbol = symbol;
            _price = initialPrice;
        }

        protected virtual void OnPriceChanged(StockPriceChangedEventArgs e)
        {
            PriceChanged?.Invoke(this, e);
        }
    }
}
