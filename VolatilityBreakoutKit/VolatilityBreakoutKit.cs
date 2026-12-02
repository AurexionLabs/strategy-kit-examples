// Volatility breakout: a close beyond the channel starts a trade only while volatility is expanding.

using AurexionLabs.Abstractions;
using AurexionLabs.Kit;

namespace VolatilityBreakoutKit;

[StrategyVersion("1.0.0")]
public partial class VolatilityBreakoutKit : KitStrategy {

    private Series _fastAtr;
    private Series _slowAtr;

    public VolatilityBreakoutKit() {
        Name = "VolatilityBreakoutKit";
        Description = "Channel breakout, taken only when volatility expands";
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period.
        kit.ShowBaseSettings(BaseFeature.Standard);

        _fastAtr = kit.Atr(FastAtrLength);
        _slowAtr = kit.Atr(SlowAtrLength);
        DefineEntries(kit);
        DefineExits(kit);
    }
}
