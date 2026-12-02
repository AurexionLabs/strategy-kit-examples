// The settings the app shows and saves. Their names are saved config keys: never rename one.

using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

public partial class OpeningRangeBreakout {

    // Opening range: the first range of the day
    [Setting("Start Hour")]
    public int StartHour { get; set; } = 9;

    [Setting("Start Minute")]
    public int StartMinute { get; set; } = 30;

    // Entry
    [Setting("Entry After Bar Close")]
    public bool EntryAfterBarClose { get; set; } = false;

    // Optional filters, all off by default
    [Setting("Use Expanding Volume filter 1")]
    public bool UseExpandingVolumeFilter1 { get; set; } = false;

    [Setting("Use Expanding Volume filter 2")]
    public bool UseExpandingVolumeFilter2 { get; set; } = false;

    [Setting("Use Engolfing Candle filter")]
    public bool UseEngolfingCandleFilter { get; set; } = false;
}
