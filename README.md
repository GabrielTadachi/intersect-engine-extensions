# Intersect Engine Extensions

Reusable C# gameplay components extracted and adapted from IMB, an independent 2D MMORPG built on [Intersect Engine](https://github.com/AscensionGameDev/Intersect-Engine).

## Modules

- [Calendar](extensions/calendar): fixed 28-day game calendar, weekday masks and eight moon phases.
- [Crafting](extensions/crafting): gesture scoring, recipe mastery, configurable thermal inertia, timed steps, sky windows, recipe annotations and recipe-book payloads.

## Build and smoke tests

Requires .NET 8 SDK. Run `dotnet build Intersect.Extensions.csproj` and `dotnet run --project tests/SmokeTests.csproj`. GitHub Actions is configured to run both. Build and test results must be checked in Actions; this is an early source release, not a verified drop-in engine plugin.

## Integration

Supply authoritative game time, calendar anchors, inventory and persistence from your engine. The library does not implement a world clock, multiplayer session management, offline maturation persistence or economy transactions. See [source provenance](docs/PROVENANCE.md) and [roadmap](ROADMAP.md).

## License

MIT; original Ascension Game Dev notice retained in LICENSE. Contributions welcome.
