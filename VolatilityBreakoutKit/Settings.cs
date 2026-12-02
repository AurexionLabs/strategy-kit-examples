// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace VolatilityBreakoutKit;

public partial class VolatilityBreakoutKit {

    // Channel
    [Setting("Channel period")]
    public int ChannelPeriod { get; set; } = 20;

    // Volatility filter
    [Setting("Fast ATR length")]
    public int FastAtrLength { get; set; } = 14;

    [Setting("Slow ATR length")]
    public int SlowAtrLength { get; set; } = 50;

    // Stop and target
    [Setting("Stop distance in ATR")]
    public double StopAtr { get; set; } = 2.0;

    [Setting("Target distance in ATR")]
    public double TargetAtr { get; set; } = 3.0;
}
