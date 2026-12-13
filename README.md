# Better Singularity Reactor Automatic Control

A source-buildable Barotrauma Mod that replaces
`HomeAndHarbor.SingularityReactor.UpdateAutoTemp` with a Harmony prefix to
provide better automatic control of the singularity reactor.

The repository **does not contain compiled Mod DLLs**. Build it locally to
produce a complete content package that can be placed in `LocalMods`.

## AI usage

The C# plugin framework, Harmony integration, build configuration, packaging
script, and documentation were developed with assistance from
**OpenAI Codex**. The project owner provided the actual control logic and
reviewed and tested the project. If you do not trust binary files, you can build
the Mod from source yourself.

## Build methods and dependencies

### Dependencies

- Windows and PowerShell 7 or Windows PowerShell 5.1.
- .NET SDK 8.0.300 or another SDK in the same 8.0 feature band.
- A legitimate installed copy of Barotrauma.
- Home & Harbor Expansion installed.
- Internet access for the first NuGet restore.

The build reads `Barotrauma.dll`, `DedicatedServer.dll`, `BarotraumaCore.dll`,
`0Harmony.dll`, and `MonoMod.Utils.dll` from the installed game, along with the matching platform's
`HomeAndHarborClient/Server.dll`. It does not modify the original game files.

### Build the Mod package

Run from the repository root:

```powershell
.\build.ps1 -NoDeploy
```

If the game cannot be found automatically:

```powershell
.\build.ps1 -NoDeploy -BarotraumaDir "D:\SteamLibrary\steamapps\common\Barotrauma"
```

Output:

```text
artifacts/Better Singularity Reactor Automatic Control/
artifacts/Better Singularity Reactor Automatic Control.zip
```

All six build targets should complete with 0 warnings and 0 errors.

### Build and install

```powershell
.\build.ps1
```

This also copies the content package to:

```text
<Barotrauma>/LocalMods/Better Singularity Reactor Automatic Control
```

Close Barotrauma before replacing the DLLs. Enable Home & Harbor Expansion and
this Mod, then accept the code-mod warning.

## Expected result

When the patch is installed successfully, the F3 console displays:

`Installed the SingularityReactor.UpdateAutoTemp replacement patch.`

When the singularity reactor's automatic control is enabled, it automatically
matches the waveform amplitude and offset.
