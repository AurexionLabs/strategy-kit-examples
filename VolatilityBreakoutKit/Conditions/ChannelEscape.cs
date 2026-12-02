// The breakout test: the last closed bar closed beyond the channel, and volatility is expanding.

using AurexionLabs.Kit;

namespace VolatilityBreakoutKit;

public partial class VolatilityBreakoutKit {

    private bool IsEscapeUpWhileVolatilityExpands() {
        return DidLastBarCloseAboveTheChannel() && IsVolatilityExpanding();
    }

    private bool IsEscapeDownWhileVolatilityExpands() {
        return DidLastBarCloseBelowTheChannel() && IsVolatilityExpanding();
    }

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

    // Expanding volatility: the short ATR leads the long one, so a quiet range is not traded.
    private bool IsVolatilityExpanding() => _fastAtr.LastClosed > _slowAtr.LastClosed;
}
