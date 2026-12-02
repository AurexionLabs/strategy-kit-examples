// EMA momentum with a trend filter: a bar that crosses the EMA starts a trade only when the filter agrees.

using AurexionLabs.Abstractions;
using AurexionLabs.Kit;

namespace EMAMomentumMTF;

// Bumped by hand on every behaviour change. 1.1.0: warm-up follows the EMA period.
[StrategyVersion("1.1.0")]
public partial class EMAMomentumMTF : KitStrategy {

    private Series _ema;
    private Series _closedFilterEma;
    private Series _formingFilterEma;

    public EMAMomentumMTF() {
        Name = "EMAMomentumMTF";
        Description = "EMA Momentum Strategy with a 15m + 1h trend filter";
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period.
        kit.ShowBaseSettings(BaseFeature.Standard);

        // The second trend-filter EMA reads the forming bar of its timeframe, which needs intrabar on.
        kit.Style(intrabar: true);

        _ema = kit.Ema(EMAPeriod);

        // Filter 1: the EMA of the closed bars of its timeframe.
        _closedFilterEma = kit.Timeframe(FilterTimeframe1).Ema(FilterEmaLength1);

        // Filter 2: the EMA that includes the forming bar of its timeframe.
        _formingFilterEma = kit.Timeframe(FilterTimeframe2).FormingEma(FilterEmaLength2);

        DefineEntries(kit);
        DefineExits(kit);
    }
}
