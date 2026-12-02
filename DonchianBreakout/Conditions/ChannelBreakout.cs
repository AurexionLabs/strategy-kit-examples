// The channel test: the last closed bar closes beyond the highest high or the lowest low of the bars before it.

using AurexionLabs.Kit;

namespace DonchianBreakout;

public partial class DonchianBreakout {

    private bool DidLastBarCloseAboveTheChannel() {
        double lastClose = LastClosedBar.Close;

        // The channel ends before the last closed bar: the breakout bar must not lift its own channel.
        double channelTop = HighestHighBefore(LastClosedBar, ChannelPeriod);

        return lastClose > channelTop;
    }

    private bool DidLastBarCloseBelowTheChannel() {
        double lastClose = LastClosedBar.Close;
        double channelBottom = LowestLowBefore(LastClosedBar, ChannelPeriod);

        return lastClose < channelBottom;
    }
}
