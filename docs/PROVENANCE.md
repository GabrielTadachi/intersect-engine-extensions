# Source provenance

The calendar and crafting components were extracted from the IMB shared framework, `Framework/Intersect.Framework.Core/GameObjects/Calendar`, `GameObjects/Potions`, and `Config/PotionsOptions.cs`. The source project carries the MIT notice retained in this repository.

Adaptations: inject calendar anchor and phase instead of accessing the engine singleton; remove item lookup from recipe steps; use explicit or default thermal configuration; remove game-specific ignition identifier; replace Newtonsoft ignore attribute with System.Text.Json equivalent. Existing Portuguese display labels remain in the source. The standalone project and smoke-test harness are new work for this repository.

No claim of historical public adoption or upstream acceptance is made. No game assets or player data are included.
