// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace TrendFollowerKit;

public sealed partial class TrendFollowerKit {

    // Entry
    [Setting("Breakout channel (bars)")]
    public int ChannelPeriod { get; set; } = 1440;

    [Setting("Trend EMA")]
    public int TrendEma { get; set; } = 200;

    [Setting("ATR length")]
    public int AtrLength { get; set; } = 14;

    // Stop and target
    [Setting("SL in ATR")]
    public double SLinAtr { get; set; } = 1.5;

    [Setting("TP in ATR")]
    public double TPinAtr { get; set; } = 6.0;

    // Pyramid adds
    /// <summary>Pyramid adds allowed per trade. The base would otherwise add on every qualifying bar.</summary>
    [Setting("Max pyramid adds per trade")]
    public int MaxAdds { get; set; } = 1;

    // Rule exit
    [Setting("Use rule exit")]
    public bool UseRuleExit { get; set; } = true;

    [Setting("Rule exit EMA")]
    public int ExitEma { get; set; } = 8;

    // Custom trailing
    [Setting("Use custom trailing")]
    public bool UseCustomTrailing { get; set; } = false;

    [Setting("Custom trail distance in ATR")]
    public double CustomTrailAtr { get; set; } = 1.5;

    [Setting("Custom trail starts after profit in ATR")]
    public double CustomTrailStartAtr { get; set; } = 1.5;
}
