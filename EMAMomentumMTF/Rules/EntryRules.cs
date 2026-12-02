// Entry rules: a bar crosses the EMA, and the trend filter (when it is switched on) agrees with that side.

using AurexionLabs.Kit;

namespace EMAMomentumMTF;

public partial class EMAMomentumMTF {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(IsLongEntrySignal);
        kit.EnterShortWhen(IsShortEntrySignal);
    }

    private bool IsLongEntrySignal() => DidABarCrossUpThroughTheEma() && DoesTheTrendFilterAllowALong();

    private bool IsShortEntrySignal() => DidABarCrossDownThroughTheEma() && DoesTheTrendFilterAllowAShort();
}
