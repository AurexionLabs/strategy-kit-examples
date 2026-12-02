// The trend filter: the last closed bar sits beyond both trend EMAs, on the trade's side. Off means every trade passes.

using AurexionLabs.Kit;

namespace EMAMomentumMTF;

public partial class EMAMomentumMTF {

    private bool DoesTheTrendFilterAllowALong() => !UseFilter || IsTheLastCloseAboveBothTrendEmas();

    private bool DoesTheTrendFilterAllowAShort() => !UseFilter || IsTheLastCloseBelowBothTrendEmas();

    private bool IsTheLastCloseAboveBothTrendEmas() {
        return LastClosedBar.Close > _closedFilterEma.LastClosed && LastClosedBar.Close > _formingFilterEma.Forming;
    }

    private bool IsTheLastCloseBelowBothTrendEmas() {
        return LastClosedBar.Close < _closedFilterEma.LastClosed && LastClosedBar.Close < _formingFilterEma.Forming;
    }
}
