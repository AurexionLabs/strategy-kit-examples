// Exit rules: the stop and the targets are set in risk units, the distance from the entry to the initial stop.

using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

public partial class OpeningRangeBreakout {

    private void DefineExits(Kit kit) {
        kit.StopLongAt(LongStopPrice);
        kit.StopShortAt(ShortStopPrice);
        kit.TargetLongAt(LongTarget1Price, tp: 1);
        kit.TargetLongAt(LongTarget2Price, tp: 2);
        kit.TargetLongAt(LongTarget3Price, tp: 3);
        kit.TargetShortAt(ShortTarget1Price, tp: 1);
        kit.TargetShortAt(ShortTarget2Price, tp: 2);
        kit.TargetShortAt(ShortTarget3Price, tp: 3);
    }

    // The stop sits SLinTicksActual risk units beyond the entry, and one more tick.
    private double LongStopPrice() => RoundTick(LongEntryPrice() - LongRiskUnit() * SLinTicksActual - TickSize);

    private double ShortStopPrice() => RoundTick(ShortEntryPrice() + ShortRiskUnit() * SLinTicksActual + TickSize);

    // Target n sits TPnInTicksActual risk units beyond the entry.
    private double LongTarget1Price() => RoundTick(LongEntryPrice() + LongRiskUnit() * TP1InTicksActual);

    private double LongTarget2Price() => RoundTick(LongEntryPrice() + LongRiskUnit() * TP2InTicksActual);

    private double LongTarget3Price() => RoundTick(LongEntryPrice() + LongRiskUnit() * TP3InTicksActual);

    private double ShortTarget1Price() => RoundTick(ShortEntryPrice() - ShortRiskUnit() * TP1InTicksActual);

    private double ShortTarget2Price() => RoundTick(ShortEntryPrice() - ShortRiskUnit() * TP2InTicksActual);

    private double ShortTarget3Price() => RoundTick(ShortEntryPrice() - ShortRiskUnit() * TP3InTicksActual);

    // The risk unit: the entry measured from the initial stop, one tick beyond the opposite edge of the range.
    private double LongRiskUnit() => LongEntryPrice() - RoundTick(_rangeLow.LastClosed - TickSize);

    private double ShortRiskUnit() => RoundTick(_rangeHigh.LastClosed + TickSize) - ShortEntryPrice();

    // The base's tick rounding. Virtual so a test host without a symbol can supply the same rounding.
    protected virtual double RoundTick(double price) => RoundToNearestTick(price);
}
