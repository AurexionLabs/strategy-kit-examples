// Optional engulfing filter: the last closed bar closes beyond the bar before it (above its high, or below its low).

using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

public partial class OpeningRangeBreakout {

    private bool DidLastBarCloseAboveTheHighOfTheBarBefore() => LastClosedBar.Close > BarBeforeTheLastClosedBar.High;

    private bool DidLastBarCloseBelowTheLowOfTheBarBefore() => LastClosedBar.Close < BarBeforeTheLastClosedBar.Low;
}
