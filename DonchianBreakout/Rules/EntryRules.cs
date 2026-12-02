// Entry rules: the last closed bar breaks out of the channel of the bars before it, long or short.

using AurexionLabs.Kit;

namespace DonchianBreakout;

public partial class DonchianBreakout {

    private void DefineEntries(Kit kit) {
        kit.EnterLongWhen(DidLastBarCloseAboveTheChannel);
        kit.EnterShortWhen(DidLastBarCloseBelowTheChannel);
    }
}
