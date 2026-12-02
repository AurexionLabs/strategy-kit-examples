// Entry rules: trade the channel break in either direction, as long as volatility expands.

using AurexionLabs.Kit;

namespace VolatilityBreakoutKit;

public partial class VolatilityBreakoutKit {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(IsEscapeUpWhileVolatilityExpands);
        kit.EnterShortWhen(IsEscapeDownWhileVolatilityExpands);
    }
}
