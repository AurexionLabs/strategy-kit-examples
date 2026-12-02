// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace DonchianBreakout;

public partial class DonchianBreakout {

    // Channel: how many closed bars the highest high and the lowest low are taken over
    [Setting("Channel Period")]
    public int ChannelPeriod { get; set; } = 20;

    // Stop and target: distance from the entry price in ATRs
    [Setting("SL in ATR")]
    public double SLinAtr { get; set; } = 2.0;

    [Setting("TP in ATR")]
    public double TPinAtr { get; set; } = 3.0;
}
