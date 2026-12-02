// Exit levels: the target is the mean, the stop sits a multiple of ATR from the price.
// Both are worked out again on every bar.

using AurexionLabs.Kit;

namespace MeanReversionKit;

public partial class MeanReversionKit {

    private void DefineExits(Kit kit) {
        kit.StopLongAt(LongStopPrice);
        kit.StopShortAt(ShortStopPrice);
        kit.TargetLongAt(MeanPrice);
        kit.TargetShortAt(MeanPrice);
    }

    private double LongStopPrice() => CurrentPrice - StopDistance();

    private double ShortStopPrice() => CurrentPrice + StopDistance();

    // The target of both sides: the mean (the EMA) as of the last closed bar.
    private double MeanPrice() => _mean.LastClosed;

    // StopAtr times the ATR of the last closed bar.
    private double StopDistance() => StopAtr * _atr.LastClosed;
}
