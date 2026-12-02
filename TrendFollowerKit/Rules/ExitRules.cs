// Exit rules: the stop and target, the rule exit on the fast EMA, and the custom trailing exit.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed partial class TrendFollowerKit {

    private void DefineExits(Kit kit) {
        DefineStopAndTarget(kit);

        if (UseRuleExit)
            DefineRuleExit(kit);

        if (UseCustomTrailing)
            DefineCustomTrailing(kit);
    }

    private void DefineStopAndTarget(Kit kit) {
        kit.StopLongAt(LongStopPrice);
        kit.StopShortAt(ShortStopPrice);
        kit.TargetLongAt(LongTargetPrice);
        kit.TargetShortAt(ShortTargetPrice);
    }

    private void DefineRuleExit(Kit kit) {
        _fastEma = kit.Ema(ExitEma);
        kit.ExitLongWhen(DidLastBarCloseBelowTheFastEma, "closeBelowFastEma");
        kit.ExitShortWhen(DidLastBarCloseAboveTheFastEma, "closeAboveFastEma");
    }

    private void DefineCustomTrailing(Kit kit) {
        kit.ExitRule(new AtrTrailingExit(_atr, CustomTrailAtr, CustomTrailStartAtr), "atrTrailing");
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
