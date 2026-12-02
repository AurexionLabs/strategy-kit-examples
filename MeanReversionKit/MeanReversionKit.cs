// Mean reversion: a close stretched outside the band is traded back toward the mean, and the stop is a multiple of ATR.

using AurexionLabs.Abstractions;
using AurexionLabs.Kit;

namespace MeanReversionKit;

[StrategyVersion("1.0.0")]
public partial class MeanReversionKit : KitStrategy {

    private Series _mean;
    private Series _lowerBand;
    private Series _upperBand;
    private Series _atr;

    public MeanReversionKit() {
        Name = "MeanReversionKit";
        Description = "Mean reversion: a stretch outside the band, exit back at the mean";
    }

    protected override void Define(Kit kit) {
        // The standard base settings: long and short switches, position size, risk units, retries, close on opposite
        // signal, holding time, pyramiding, weekdays, the first session window and the ATR period.
        kit.ShowBaseSettings(BaseFeature.Standard);

        _mean = kit.Ema(MeanPeriod);
        _lowerBand = kit.BollingerLower(BandPeriod, BandDeviations);
        _upperBand = kit.BollingerUpper(BandPeriod, BandDeviations);
        _atr = kit.Atr(AtrLength);
        DefineEntries(kit);
        DefineExits(kit);
    }
}
