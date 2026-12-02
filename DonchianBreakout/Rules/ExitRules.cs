// Exit rules: stop and target sit a set number of ATRs from the entry price and stay fixed while the trade is open.

using AurexionLabs.Kit;

namespace DonchianBreakout;

public partial class DonchianBreakout {

    private void DefineExits(Kit kit) {
        kit.StopLongAt(LongStopPrice);
        kit.StopShortAt(ShortStopPrice);
        kit.TargetLongAt(LongTargetPrice);
        kit.TargetShortAt(ShortTargetPrice);
    }

    private double LongStopPrice() => EntryPrice - StopDistance();

    private double ShortStopPrice() => EntryPrice + StopDistance();

    private double LongTargetPrice() => EntryPrice + TargetDistance();

    private double ShortTargetPrice() => EntryPrice - TargetDistance();

    // SLinAtr times the ATR of the last closed bar.
    private double StopDistance() => SLinAtr * _atr.LastClosed;

    // TPinAtr times the ATR of the last closed bar.
    private double TargetDistance() => TPinAtr * _atr.LastClosed;
}
