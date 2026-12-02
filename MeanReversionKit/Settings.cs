// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace MeanReversionKit;

public partial class MeanReversionKit {

    // Mean and band
    [Setting("Mean period")]
    public int MeanPeriod { get; set; } = 20;

    [Setting("Band period")]
    public int BandPeriod { get; set; } = 20;

    [Setting("Band widths (standard deviations)")]
    public double BandDeviations { get; set; } = 2.0;

    // Stop
    [Setting("ATR length")]
    public int AtrLength { get; set; } = 14;

    [Setting("Stop distance in ATR")]
    public double StopAtr { get; set; } = 2.0;
}
