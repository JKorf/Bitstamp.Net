using Bitstamp.Net.Interfaces.Clients;
using CryptoExchange.Net.OrderBook.V2;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;

namespace Bitstamp.Net.SymbolOrderBooks
{
    /// <summary>
    /// Client order book factory
    /// </summary>
    public class BitstampClientOrderBookFactory : ClientOrderBookFactory, IClientOrderBookFactory
    {
        /// <summary>
        /// ctor
        /// </summary>
        public BitstampClientOrderBookFactory(ILoggerFactory logger, IBitstampSharedApiClient api) : base(logger, api)
        {
        }

        /// <inheritdoc />
        public override IClientOrderBook Create(SharedSymbol symbol, int? levels = null, ExchangeParameters? exchangeParameters = null)
        {
            var config = new BookConfig(levels, levels)
            {
                MinFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(1000),
                MaxFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(2000),
            };
            return Create(symbol, config, exchangeParameters);
        }
    }
}
