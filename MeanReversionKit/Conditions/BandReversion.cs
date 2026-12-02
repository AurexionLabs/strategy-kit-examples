// The stretch test: the last closed bar ended outside the band and turned back toward it.

using AurexionLabs.Kit;

namespace MeanReversionKit;

public partial class MeanReversionKit {

    private bool IsStretchedBelowTheBand() {
        return DidLastBarCloseBelowTheLowerBand() && DidLastBarCloseHigherThanTheBarBefore();
    }

    private bool IsStretchedAboveTheBand() {
        return DidLastBarCloseAboveTheUpperBand() && DidLastBarCloseLowerThanTheBarBefore();
    }

    private bool DidLastBarCloseBelowTheLowerBand() => LastClosedBar.Close < _lowerBand.LastClosed;

    private bool DidLastBarCloseAboveTheUpperBand() => LastClosedBar.Close > _upperBand.LastClosed;

    private bool DidLastBarCloseHigherThanTheBarBefore() => LastClosedBar.Close > BarBeforeTheLastClosedBar.Close;

    private bool DidLastBarCloseLowerThanTheBarBefore() => LastClosedBar.Close < BarBeforeTheLastClosedBar.Close;
}
