// Entry rules: every optional filter that is switched on must pass; the stop entry sits one tick beyond the range edge.

using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

public partial class OpeningRangeBreakout {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(IsLongEntrySignal);
        kit.EnterShortWhen(IsShortEntrySignal);
        kit.EntryLongAt(LongEntryPrice);
        kit.EntryShortAt(ShortEntryPrice);
    }

    private bool IsLongEntrySignal() => PassesTheLongFilters() && IsLongBreakout();

    private bool IsShortEntrySignal() => PassesTheShortFilters() && IsShortBreakout();

    private bool PassesTheLongFilters() {
        if (!PassesTheVolumeFilters())
            return false;

        if (UseEngolfingCandleFilter && !DidLastBarCloseAboveTheHighOfTheBarBefore())
            return false;

        return true;
    }

    private bool PassesTheShortFilters() {
        if (!PassesTheVolumeFilters())
            return false;

        if (UseEngolfingCandleFilter && !DidLastBarCloseBelowTheLowOfTheBarBefore())
            return false;

        return true;
    }

    // The stop entry: one tick beyond the range edge, or beyond the last closed bar's close after bar close.
    private double LongEntryPrice() {
        if (EntryAfterBarClose)
            return LastClosedBar.Close + TickSize;

        return _rangeHigh.LastClosed + TickSize;
    }

    private double ShortEntryPrice() {
        if (EntryAfterBarClose)
            return LastClosedBar.Close - TickSize;

        return _rangeLow.LastClosed - TickSize;
    }
}
