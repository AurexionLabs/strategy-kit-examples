// A breakout trend follower on the kit: Define reads top to bottom as the setup, the levels, then the rules.
// Settings are in Settings.cs; rules, conditions and trade management are in the folders beside this file.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed partial class TrendFollowerKit : KitStrategy {

    private Series _atr;
    private Series _trendEma;
    private Series _fastEma;
    private OpenTrade _trade;

    public TrendFollowerKit() {
        Name = "TrendFollowerKit";
        Description = "Breakout trend follower: trailing, break-even, one add, rule exit, max hold (kit)";
        SetFollowDefaults();
    }

    // Follow-the-trade defaults; the app's run settings override these (they apply to direct construction only).
    private void SetFollowDefaults() {
        AutoBreakEven = true;
        BreakEvenAfterTicks = 1.0;
        BreakEvenPlusTicks = 1;
        TrailSL = true;
        StartTrailSLAfterTicks = 1.5;
        TrailingSLTicks = 1.0;
        Pyramiding = true;
        PyramidMinProfitR = 0.7;
        PyramidSizeFactor = 0.5;
        MaxHoldingSecs = 600;
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period; plus break-even
        // and trailing.
        kit.ShowBaseSettings(BaseFeature.Standard, BaseFeature.BreakEven, BaseFeature.Trailing);

        // Stop and target are worked out once, when the trade opens, and are then followed.
        kit.Style(targets: Targets.FixedAtEntry);

        _atr = kit.Atr(AtrLength);
        _trendEma = kit.Ema(TrendEma);
        _trade = kit.Trade;

        DefineEntries(kit);
        DefineExits(kit);
    }

    protected override void OnRun() {
        base.OnRun();
        ResolveTrailingChoice();
    }

    // Two trailing mechanisms on one trade would fight, so the custom trailing switches the base's trailing stop off.
    // Internal so a unit test can call it without a host.
    internal void ResolveTrailingChoice() {
        if (UseCustomTrailing)
            TrailSL = false;
    }
}
