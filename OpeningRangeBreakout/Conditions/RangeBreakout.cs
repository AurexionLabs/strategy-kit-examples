// The breakout test against the opening range, read from the last closed bar. By default the price must be
// inside the range; with the after-close setting the bar must open inside it and close beyond its edge.

using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

public partial class OpeningRangeBreakout {

    private bool IsLongBreakout() {
        if (!EntryAfterBarClose)
            return IsPriceInsideTheRange();

        return DidLastBarOpenInsideTheRange() && DidLastBarCloseAboveTheRange();
    }

    private bool IsShortBreakout() {
        if (!EntryAfterBarClose)
            return IsPriceInsideTheRange();

        return DidLastBarOpenInsideTheRange() && DidLastBarCloseBelowTheRange();
    }

    private bool IsPriceInsideTheRange() => IsInsideTheRange(CurrentPrice);

    private bool DidLastBarOpenInsideTheRange() => IsInsideTheRange(LastClosedBar.Open);

    private bool DidLastBarCloseAboveTheRange() => LastClosedBar.Close > _rangeHigh.LastClosed;

    private bool DidLastBarCloseBelowTheRange() => LastClosedBar.Close < _rangeLow.LastClosed;

    // Strictly inside the range of the last closed bar.
    private bool IsInsideTheRange(double price) => price < _rangeHigh.LastClosed && price > _rangeLow.LastClosed;
}
