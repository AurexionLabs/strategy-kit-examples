// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace EMAMomentumMTF;

public partial class EMAMomentumMTF {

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

    // Trend filter: the closed bar must sit beyond both EMAs, on the trade's side
    [Setting("Use trend filter")]
    public bool UseFilter { get; set; } = true;

    [Setting("Filter timeframe 1")]
    public string FilterTimeframe1 { get; set; } = "15m";

    [Setting("Filter EMA length 1 (closed bar)")]
    public int FilterEmaLength1 { get; set; } = 20;

    [Setting("Filter timeframe 2")]
    public string FilterTimeframe2 { get; set; } = "1h";

    [Setting("Filter EMA length 2 (forming bar)")]
    public int FilterEmaLength2 { get; set; } = 20;
}
