// Donchian channel breakout: a close beyond the channel's high or low opens the trade, with stop and target in ATR.

using AurexionLabs.Abstractions;
using AurexionLabs.Kit;

namespace DonchianBreakout;

[StrategyVersion("1.1.0")] // Bumped by hand on every behaviour change.
public partial class DonchianBreakout : KitStrategy {

    private Series _atr;

    public DonchianBreakout() {
        Name = "DonchianBreakout";
        Description = "Donchian Channel Volatility Breakout";
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period.
        kit.ShowBaseSettings(BaseFeature.Standard);

        // Stop and target are worked out once, when the trade opens, and do not move while it is open.
        // After a restart the open trade and its resting stop and target are taken over from the venue, not recomputed.
        kit.Style(targets: Targets.FixedAtEntry, adoptOpenTradeAfterRestart: true);

        _atr = kit.Atr(AtrPeriod);
        DefineEntries(kit);
        DefineExits(kit);
    }
}
