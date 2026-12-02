// Exit levels: the stop sits from the EMA and the target from the price, in points or in percent.
// Both are worked out again on every bar.

using AurexionLabs.Kit;

namespace EMAMomentumMTF;

public partial class EMAMomentumMTF {

    private void DefineExits(Kit kit) {
        kit.StopLongAt(LongStopPrice);
        kit.StopShortAt(ShortStopPrice);
        kit.TargetLongAt(LongTargetPrice);
        kit.TargetShortAt(ShortTargetPrice);
    }

    private double LongStopPrice() => EmaPrice() - StopDistance(EmaPrice());

    private double ShortStopPrice() => EmaPrice() + StopDistance(EmaPrice());

    private double LongTargetPrice() => CurrentPrice + TargetDistance(CurrentPrice);

    private double ShortTargetPrice() => CurrentPrice - TargetDistance(CurrentPrice);

    // The EMA as of the last closed bar.
    private double EmaPrice() => _ema.LastClosed;

    // Points, or a percent of the EMA when the percent setting is above zero.
    private double StopDistance(double emaPrice) =>
        SLinPercentFromEMA > 0 ? emaPrice * SLinPercentFromEMA / 100.0 : SLinPointsFromEMA;

    // Points, or a percent of the price when the percent setting is above zero. One distance serves every target leg.
    private double TargetDistance(double price) =>
        TPinPercent > 0 ? price * TPinPercent / 100.0 : TPinPoints;
}
