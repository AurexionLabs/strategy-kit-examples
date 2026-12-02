// Optional volume filters: the last closed bar beats the average of the ten bars before it, or the bar before it.

using AurexionLabs.Kit;

namespace OpeningRangeBreakout;

public partial class OpeningRangeBreakout {

    private const int AverageBars = 10;

    private bool PassesTheVolumeFilters() {
        if (UseExpandingVolumeFilter1 && !IsVolumeAboveTheAverage())
            return false;

        if (UseExpandingVolumeFilter2 && !IsVolumeAboveTheBarBefore())
            return false;

        return true;
    }

    private bool IsVolumeAboveTheAverage() {
        double average = AverageVolumeBeforeTheLastClosedBar();

        return LastClosedBar.Volume > average;
    }

    private bool IsVolumeAboveTheBarBefore() => LastClosedBar.Volume > BarBeforeTheLastClosedBar.Volume;

    // The average volume of the ten closed bars before the last closed bar.
    private double AverageVolumeBeforeTheLastClosedBar() {
        double sum = 0;

        for (int barsBefore = 1; barsBefore <= AverageBars; barsBefore++)
            sum += BarsBeforeTheLastClosedBar(barsBefore).Volume;

        return sum / AverageBars;
    }
}
