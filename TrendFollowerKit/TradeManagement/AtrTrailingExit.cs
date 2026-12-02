// Chandelier-style exit: after enough profit, close when a closed bar ends too far back from the best price.
// Best price and profit come from the kit's open trade, so the class keeps no state of its own.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed class AtrTrailingExit : IExitRule {
    private readonly Series _atr;
    private readonly double _distanceAtr;
    private readonly double _startAtr;

    public AtrTrailingExit(Series atr, double distanceAtr, double startAtr) {
        _atr = atr;
        _distanceAtr = distanceAtr;
        _startAtr = startAtr;
    }

    public bool ShouldExit(ExitContext context) => HasStarted(context.Trade) && ClosedBeyondTrail(context);

    // The trail only applies once the best profit has reached the start distance.
    private bool HasStarted(OpenTrade trade) => trade.BestProfit >= _startAtr * _atr.LastClosed;

    private bool ClosedBeyondTrail(ExitContext context) {
        double trail = _distanceAtr * _atr.LastClosed;
        double lastClose = context.LastClosedBar.Close;
        double bestPrice = context.Trade.BestPrice;

        if (context.Trade.Side == Side.Long)
            return lastClose < bestPrice - trail;

        return lastClose > bestPrice + trail;
    }
}
