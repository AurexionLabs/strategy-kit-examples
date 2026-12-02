// Opening range breakout: the first range of the day sets the levels; a breakout of that range opens the trade.

using AurexionLabs.Abstractions;
using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

[StrategyVersion("1.0.0")] // Bumped by hand on every behaviour change.
public partial class OpeningRangeBreakout : KitStrategy {

    private Series _rangeHigh;
    private Series _rangeLow;

    public OpeningRangeBreakout() {
        Name = "OpeningRangeBreakout";
        Description = "OpeningRangeBreakout Strategy";
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period; plus take-profit
        // sizes, take-profit risk units, break-even and trailing.
        kit.ShowBaseSettings(BaseFeature.Standard, BaseFeature.TakeProfitSizes, BaseFeature.TakeProfitRiskUnits,
            BaseFeature.BreakEven, BaseFeature.Trailing);

        // The entry is a stop order, and a long and a short may wait at the same time.
        // The stop and the targets are worked out again on every bar. The base's paused entry for today is switched on.
        kit.Style(entry: Entry.Stop, targets: Targets.MoveEveryBar, bothSidesEntry: true, pausedEntryForToday: true);

        _rangeHigh = kit.OpeningRange(StartHour, StartMinute, high: true);
        _rangeLow = kit.OpeningRange(StartHour, StartMinute, high: false);
        DefineEntries(kit);
        DefineExits(kit);
    }

    // The closed bar this many bars before the last closed bar.
    private ClosedBar BarsBeforeTheLastClosedBar(int count) => ClosedBarAgo(LastClosedBar.BarsAgo + count);
}
