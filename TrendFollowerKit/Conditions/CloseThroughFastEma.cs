// The rule exit test: a closed bar that ends on the far side of the fast EMA says the trend has turned.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed partial class TrendFollowerKit {

    private bool DidLastBarCloseBelowTheFastEma() => LastClosedBar.Close < _fastEma.LastClosed;

    private bool DidLastBarCloseAboveTheFastEma() => LastClosedBar.Close > _fastEma.LastClosed;
}
