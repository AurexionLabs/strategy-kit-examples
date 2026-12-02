// Entry rules: buy the stretch below the band and sell the stretch above it.

using AurexionLabs.Kit;

namespace MeanReversionKit;

public partial class MeanReversionKit {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(IsStretchedBelowTheBand);
        kit.EnterShortWhen(IsStretchedAboveTheBand);
    }
}
