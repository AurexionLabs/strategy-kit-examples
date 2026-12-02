// Entry rules: a breakout of the channel with the trend, long and short.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed partial class TrendFollowerKit {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(IsLongBreakoutEntry, "breakoutLong");
        kit.EnterShortWhen(IsShortBreakoutEntry, "breakoutShort");
    }

    private bool IsLongBreakoutEntry() => CanEnterOrAdd() && DidLastBarBreakOutUpWithTheTrend();

    private bool IsShortBreakoutEntry() => CanEnterOrAdd() && DidLastBarBreakOutDownWithTheTrend();

    // Flat, or an open trade still under its add cap: the base asks this rule again for each pyramid add.
    private bool CanEnterOrAdd() => !_trade.IsOpen || _trade.AddsFilled < MaxAdds;
}
