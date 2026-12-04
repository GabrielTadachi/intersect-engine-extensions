# Game calendar

Extracted from IMB's shared framework. A fixed 28-day cycle starts on Sunday, with eight configurable-anchor moon phases. Dates before the anchor wrap correctly. This is a game calendar, not an astronomical ephemeris or a persistent world clock.

Use `GameCalendar.GetCycleDay` and `GetMoonPhase` with the same game time and anchor on client and server.
