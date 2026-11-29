# MACE — revived build

MACE 1.11.2 generates cities for legacy Minecraft Anvil worlds. This first
modernization retains the original GUI, generator, numeric block IDs and
bundled templates. It does **not** convert worlds to modern flattened block
states or guarantee preservation of modded data when editing a save.

## Build and run on Windows

Install the .NET 10 SDK and initialize the pinned library checkout before building:

```sh
git submodule update --init --recursive
```

```sh
dotnet build Mace.csproj -c Release -f net10.0-windows
dotnet run --project Mace.csproj -c Release -f net10.0-windows
```

The modern target uses [neoSubstrate](https://github.com/NBTLoupe/neoSubstrate),
a .NET 10 modernization of the original Substrate API, pinned at commit
`b5f21db48749515ce004e84482c9f679eef9aa5b` as a Git submodule. Its upstream is archived, so this
is a reproducible compatibility baseline, not a promise of future maintenance.
The Substrate 2.x NuGet prerelease was rejected because it removes the legacy
Anvil APIs used by MACE. Test generated worlds before trusting any valuable save.
For comparison, the original bundled DLL can be selected explicitly with
`-p:UseLegacySubstrate=true` when building the modern target. Use a clean
restore/build when switching dependency variants.

## Linux (transitional Mono build)

Modern .NET WinForms is Windows-only. Until the interface is ported, the
Linux build uses the original forms and Substrate DLL on .NET Framework
4.8 via Mono. On Mint/Ubuntu:

```sh
sudo apt install mono-complete libgdiplus
git submodule update --init --recursive
dotnet build Mace.csproj -c Release -f net48
mono bin/Release/net48/Mace.exe
```

The .NET 10 SDK is needed to build, but not to run this Mono distribution.
You can alternatively extract the MACE-linux-mono artifact from GitHub
Actions and run `mono Mace.exe` in the extracted distribution.

## Save locations

Defaults remain the platform's Minecraft saves directory. Set
`MACE_SAVES_DIRECTORY` to an **absolute** PrismLauncher instance saves
directory (or a disposable test directory) to override it. For example:

```sh
MACE_SAVES_DIRECTORY="$HOME/mace-test-saves" mono bin/Release/net48/Mace.exe
```

MACE's bundled Resources directory travels with the executable.
The `--smoke-test` mode checks resource files, opens the original template
through Substrate, and opens/closes the main form without generating a world.
CI builds and smoke-tests both targets and publishes platform artifacts.
Full generation tests and native cross-platform UI work are separate tasks.

Original documentation: [Readme.txt](Readme.txt). Original license: GPLv3.
