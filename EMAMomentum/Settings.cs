// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace EMAMomentum;

public partial class EMAMomentum {

    // EMA
    [Setting("EMA Period")]
    public int EMAPeriod { get; set; } = 72;

    // Take profit and stop loss: points, or a percent of price when the percent setting is above zero
    [Setting("TP in points")]
    public double TPinPoints { get; set; } = 25;

    [Setting("SL in points from EMA")]
    public double SLinPointsFromEMA { get; set; } = 25;

    [Setting("TP in % of price (0 = use points)")]
    public double TPinPercent { get; set; } = 0;

    [Setting("SL in % of price from EMA (0 = use points)")]
    public double SLinPercentFromEMA { get; set; } = 0;
}
