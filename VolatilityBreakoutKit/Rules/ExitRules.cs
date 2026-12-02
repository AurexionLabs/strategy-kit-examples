// Exit levels: the stop and the target are multiples of ATR from the price. Both are worked out again on every bar.

using AurexionLabs.Kit;

namespace VolatilityBreakoutKit;

public partial class VolatilityBreakoutKit {

    private void DefineExits(Kit kit) {
        kit.StopLongAt(LongStopPrice);
        kit.StopShortAt(ShortStopPrice);
        kit.TargetLongAt(LongTargetPrice);
        kit.TargetShortAt(ShortTargetPrice);
    }

    private double LongStopPrice() => CurrentPrice - StopDistance();

    private double ShortStopPrice() => CurrentPrice + StopDistance();

    private double LongTargetPrice() => CurrentPrice + TargetDistance();

    private double ShortTargetPrice() => CurrentPrice - TargetDistance();

    // StopAtr times the fast ATR of the last closed bar.
    private double StopDistance() => StopAtr * _fastAtr.LastClosed;

    // TargetAtr times the fast ATR of the last closed bar.
    private double TargetDistance() => TargetAtr * _fastAtr.LastClosed;
}
