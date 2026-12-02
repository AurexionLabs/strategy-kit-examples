// The breakout test: a closed bar closes beyond the channel built from the bars before it, on the trend's side.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed partial class TrendFollowerKit {

    private bool DidLastBarBreakOutUpWithTheTrend() {
        return DidLastBarCloseAboveTheChannel() && DidLastBarCloseAboveTheTrendEma();
    }

    private bool DidLastBarBreakOutDownWithTheTrend() {
        return DidLastBarCloseBelowTheChannel() && DidLastBarCloseBelowTheTrendEma();
    }

    // The channel ends before the last closed bar: the breakout bar must not lift its own channel.
    private bool DidLastBarCloseAboveTheChannel() {
        double lastClose = LastClosedBar.Close;
        double channelTop = HighestHighBefore(LastClosedBar, ChannelPeriod);

        return lastClose > channelTop;
    }

    private bool DidLastBarCloseBelowTheChannel() {
        double lastClose = LastClosedBar.Close;
        double channelBottom = LowestLowBefore(LastClosedBar, ChannelPeriod);

        return lastClose < channelBottom;
    }

    private bool DidLastBarCloseAboveTheTrendEma() => LastClosedBar.Close > _trendEma.LastClosed;

    private bool DidLastBarCloseBelowTheTrendEma() => LastClosedBar.Close < _trendEma.LastClosed;
}
