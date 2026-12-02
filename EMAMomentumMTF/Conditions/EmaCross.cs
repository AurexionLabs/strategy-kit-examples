// The cross test: a bar crossed the EMA, and the last closed bar ends on the new side of it.

using AurexionLabs.Kit;

namespace EMAMomentumMTF;

public partial class EMAMomentumMTF {

    private bool DidABarCrossUpThroughTheEma() {
        return DidTheBarBeforeTheLastOpenBelowAndCloseAboveTheEma() && DidTheLastBarOpenAndCloseAboveTheEma();
    }

    private bool DidABarCrossDownThroughTheEma() {
        return DidTheBarBeforeTheLastOpenAboveAndCloseBelowTheEma() && DidTheLastBarOpenAndCloseBelowTheEma();
    }

    private bool DidTheBarBeforeTheLastOpenBelowAndCloseAboveTheEma() =>
        DidBarOpenBelowAndCloseAbove(BarBeforeTheLastClosedBar, _ema);

    private bool DidTheBarBeforeTheLastOpenAboveAndCloseBelowTheEma() =>
        DidBarOpenAboveAndCloseBelow(BarBeforeTheLastClosedBar, _ema);

    private bool DidTheLastBarOpenAndCloseAboveTheEma() => DidBarOpenAndCloseAbove(LastClosedBar, _ema);

    private bool DidTheLastBarOpenAndCloseBelowTheEma() => DidBarOpenAndCloseBelow(LastClosedBar, _ema);
}
