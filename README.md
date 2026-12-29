# UCH Unlock All

BepInEx 5 plugin for Ultimate Chicken Horse: all levels, characters and outfits are unlocked from the start.

The unlocks only exist in memory. The save file keeps your real progress, and the unlock-related
Steam achievements are checked against that real progress. Remove the plugin and everything is as before.

## Install

Download the zip from the [latest release](https://github.com/Tobias2888/UCH-UnlockAll/releases/latest), then in
r2modman: Settings > Import local mod.

## Build

    dotnet build -c Release -t:Package

The zip ends up in `dist/`.

The build needs the game and an r2modman profile with BepInEx. If they are not in the default places, pass
`-p:GameDir=...` and `-p:ProfileDir=...`, or set both in a `Directory.Build.props`.

## License

[MIT](LICENSE)
