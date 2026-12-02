// Entry rules: a bar crosses the EMA and closes on the new side of it, long or short.

using AurexionLabs.Kit;

namespace EMAMomentum;

public partial class EMAMomentum {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(DidABarCrossUpThroughTheEma);
        kit.EnterShortWhen(DidABarCrossDownThroughTheEma);
    }
}
