# AurexionLabs Strategy Kit examples

This repository holds example trading strategies written with the AurexionLabs Strategy Kit. Each folder is one finished strategy in C#, split into small files for its settings, conditions and rules. You can copy an example, change it and build it on your own machine. The examples are free to copy and adapt under the MIT licence (see [LICENSE](LICENSE)).

## The examples

| Example | What it shows | Main file |
| --- | --- | --- |
| DonchianBreakout | A close beyond the highest high or lowest low of the 20 bars before the last closed bar opens a trade, long or short. Stop and target are 2.0 and 3.0 ATR from the entry price and stay fixed at entry. The ATR length comes from the kit's base settings. | `DonchianBreakout/DonchianBreakout.cs` |
| EMAMomentum | A bar that crosses the 72-period EMA, and closes on the new side of it, opens a trade in that direction. The stop sits 25 points from the EMA and the target 25 points from the entry price. Percent settings replace the points when they are above zero. | `EMAMomentum/EMAMomentum.cs` |
| EMAMomentumMTF | The EMA cross of EMAMomentum with a trend filter that is on by default. A long needs the last closed bar above a 20-period EMA on the 15-minute timeframe and a 20-period EMA on the 1-hour timeframe (the 1-hour one reads the forming bar); a short needs the mirror. The filter can be switched off. | `EMAMomentumMTF/EMAMomentumMTF.cs` |
| MeanReversionKit | A close outside the 2-deviation band of a 20-period Bollinger band that turns back toward it opens a trade against the stretch. The target is the 20-period EMA (the mean). The stop is 2.0 ATR from the entry price. | `MeanReversionKit/MeanReversionKit.cs` |
| OpeningRangeBreakout | The opening range that starts at 09:30 sets the levels, and a breakout of that range opens a trade: a stop entry one tick beyond the range edge, or after bar close when that setting is on. The stop and up to three take-profit targets are set in risk units. Break-even and trailing come from the kit's base features. Three optional filters (two expanding-volume tests and an engulfing-candle test) are off by default. | `OpeningRangeBreakout/OpeningRangeBreakout.cs` |
| TrendFollowerKit | A close beyond the highest high or lowest low of 1440 bars, on the side of a 200-period EMA trend, opens a trade. The stop is 1.5 ATR and the target 6.0 ATR from the entry price. Break-even and trailing stop are on. One pyramid add is allowed once the trade has 0.7 R of profit. A rule exit fires when a closed bar ends beyond the 8-period EMA. The example sets a maximum holding time of 600 seconds. An ATR trailing exit is in `TradeManagement/` and is off by default. | `TrendFollowerKit/TrendFollowerKit.cs` |
| VolatilityBreakoutKit | A close beyond the 20-bar channel opens a trade only while the 14-bar ATR is above the 50-bar ATR (volatility expanding). The stop is 2.0 ATR and the target 3.0 ATR from the entry price, using the 14-bar ATR. | `VolatilityBreakoutKit/VolatilityBreakoutKit.cs` |

These are examples of how to write a strategy. They are not trading advice, and this repository makes no claim about how any of them performs.

## Build an example

You need AurexionLabs installed. Nothing else is needed: no .NET SDK and no other tools on your computer.

1. Copy the example's folder (for example `DonchianBreakout/`) into the `strategies` folder inside the data folder you chose when you installed AurexionLabs. On Windows the default is `%LOCALAPPDATA%\AurexionLabs\strategies`. On Linux it is the `strategies` folder inside the folder you chose during install.
2. Open the Strategies page. If the folder does not show yet, click **Check for new folders**. The folder is listed under **Strategy sources**. Click **Set up and build** on its row. The log shows the build, which runs inside AurexionLabs.
3. When the build is done, the strategy is a card in the backtester. You can also open it with **Edit in Studio** on its row.

## Folder layout

Every example follows the same layout:

- `<Name>.cs` - the class, its name and description, and the `Define` method that sets up the indicators, entry rules and exits.
- `Settings.cs` - the settings the software shows and saves, with their defaults.
- `Conditions/` - one entry or exit test per file.
- `Rules/EntryRules.cs` and `Rules/ExitRules.cs` - the rules that wire the conditions into long and short entries and exits.
- `TradeManagement/` (optional) - custom exits that follow the trade, such as a trailing exit.
- `Indicators/` (optional) - your own indicator classes. None of the examples here has one.

## Links

- [Develop with AurexionLabs](https://aurexionlabs.net/develop/): writing strategies, the assistant, importing models from Python.
- [Strategies and the studio](https://aurexionlabs.net/docs/backtesting/strategies-and-studio/): how a strategy is created, checked, built and changed.

## Risk

Trading crypto derivatives can lose more than expected, and leverage magnifies losses. Backtests and paper results are simulations and do not predict future results. You decide and are responsible for every trade, including everything your own strategy logic does. Start on your exchange's demo account. The full [risk statement](https://aurexionlabs.net/risk/) applies.
