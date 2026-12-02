// EMA momentum: a bar that crosses the EMA starts a trade. The stop sits from the EMA, the target from the price.

using AurexionLabs.Abstractions;
using AurexionLabs.Kit;

namespace EMAMomentum;

[StrategyVersion("1.1.0")] // Bumped by hand on every behaviour change.
public partial class EMAMomentum : KitStrategy {

    private Series _ema;

    public EMAMomentum() {
        Name = "EMAMomentum";
        Description = "EMA Momentum Strategy";
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period.
        kit.ShowBaseSettings(BaseFeature.Standard);

        _ema = kit.Ema(EMAPeriod);
        DefineEntries(kit);
        DefineExits(kit);
    }
}
