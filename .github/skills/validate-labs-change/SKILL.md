---
name: validate-labs-change
description: Build, test and pack a change to a Labs component, root props, CI workflow or the tooling submodule pointer the way CI does, for the uwp (WinUI 2), wasdk and wasm (WinUI 3) legs, plus the generator tests CI never runs and CI's XAML style check. Use before declaring any change under components/, Directory.Build.props/targets, Windows.Toolkit.Common.props, global.json or .github/workflows done. Scripts run in place from the repo root; this skill lists what they dirty and how to clean it.
---

# Validate a Labs change

Run everything from the repo root (the scripts use `./tooling/...` relative to the current directory).

## Prerequisites
- `tooling/` initialized, `dotnet tool restore` done, Visual Studio MSBuild (`...\MSBuild\Current\Bin\amd64`) on `PATH` (otherwise `GenerateSingleSolution.ps1` blocks on a keypress prompt), `vstest.console.exe` from `Common7\IDE\CommonExtensions\Microsoft\TestWindow\`.
- `wasm`, `macos`, `ios` and `android` need workloads: `dotnet tool run uno-check --target <leg>` (CI runs it for every leg except `wasdk`, `wpf` and `linuxgtk`). uno-check ignores `global.json` and targets the newest installed SDK (CI deletes newer SDKs first), so with a newer SDK installed the pinned one still lacks the workloads.

## 1. Pick what to build
- Components touched by your commits: `./tooling/Get-Changed-Components.ps1 origin/main HEAD` (committed changes only, runs `git fetch`; returns `all` when anything outside `components/` changed or nothing under it did).
- Which of them a leg can build: `./tooling/MultiTarget/Filter-Supported-Components.ps1 -Components A,B -MultiTargets uwp -WinUIMajorVersion 2`.
- A root/props/workflow/pointer change affects every component: build the all-components solution without `-Components`, or at least one XAML component plus `AppServices` and `DependencyPropertyGenerator`.

## 2. Build a leg (repeat per leg)
```powershell
# legs: -MultiTargets uwp -WinUIMajorVersion 2 | wasdk ... 3 | wasm ... 3
./tooling/GenerateAllSolution.ps1 -MultiTargets uwp -Components Shimmer -WinUIMajorVersion 2 -Launch $false
msbuild.exe CommunityToolkit.AllComponents.slnx /restore /nowarn:MSB4011 -p:Configuration=Release /m
```
- Generation can fail with exit code 0: confirm `Generated solution ... with N projects` before building. `/nowarn:MSB4011` is what CI passes (component csprojs import `Directory.Build.props` explicitly).
- CI runs generation under `powershell -version 5.1`; use it too if a script behaves differently under `pwsh`.
- Switching between `uwp` and `wasdk`: delete `bin`/`obj` first (see the repo-wide instructions).
- Local approximation of `wasm-linux`: `dotnet build tooling/ProjectHeads/AllComponents/Wasm` after a default `GenerateAllSolution.ps1 -Launch $false`. It cannot catch the case-sensitivity problems that job exists for.

## 3. Run tests
- UWP component tests need the component's own solution, because the all-components `Tests.Uwp` head reports "No test is available":
  ```powershell
  ./tooling/ProjectHeads/GenerateSingleSampleHeads.ps1 -MultiTargets uwp -winui 2 -componentPath C:\full\path\components\Shimmer -Launch $false
  msbuild.exe components\Shimmer\Shimmer.slnx /restore /nowarn:MSB4011 -p:Configuration=Release /m
  vstest.console.exe (Get-ChildItem components\Shimmer\heads -Recurse -Filter Shimmer.Tests.Uwp.build.appxrecipe).FullName /Framework:FrameworkUap10
  ```
  This breaks for components whose per-component solution contains generator test projects (see the components instructions).
- WinAppSdk tests: same flow with `-MultiTargets wasdk -winui 3` and `Tests.Wasdk` (CI runs them from the all-components head); they need the .NET runtime matching the test head's TFM, otherwise the host will not launch.
- Generator tests: enable the MultiTarget their TFM needs, test, then clean up (step 6):
  ```powershell
  pwsh -Command "./tooling/MultiTarget/UseTargetFrameworks.ps1 -MultiTargets uwp"                # DependencyPropertyGenerator
  dotnet test components\DependencyPropertyGenerator\CommunityToolkit.DependencyPropertyGenerator.Tests -c Release
  pwsh -Command "./tooling/MultiTarget/UseTargetFrameworks.ps1 -MultiTargets uwp,netstandard"    # AppServices
  dotnet test components\AppServices\AppServices.SourceGenerators.Tests -c Release
  ```
  (An array needs `-Command`; `-File` passes `uwp,netstandard` as one string.)

## 4. Pack
```powershell
mkdir C:\out; ./tooling/Build-Toolkit-Components.ps1 -MultiTargets uwp -Components Shimmer -WinUIMajorVersion 2 -PreviewVersion pull-1.2 -NupkgOutput C:\out -Release
```
The output directory must exist. Expect e.g. `CommunityToolkit.Labs.Uwp.Controls.Shimmer.<Major>.<Minor>.<yyMMdd>-pull-1.2.nupkg`. CI packs with `-MultiTargets all` once per `-WinUIMajorVersion` 0, 2 and 3: `0` for components with no uwp/wasdk/Uno target (`Extensions.DependencyInjection`), `2` also covers `AppServices`' netstandard TFM. This is the only place netstandard code is compiled, so run it for such components.

## 5. XAML style
`./ApplyXamlStyling.ps1` (changed files, in place) or `./ApplyXamlStyling.ps1 -Passive` (what CI runs: all files including `tooling/`).

## 6. Clean up
- `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`; `git status` must not list `tooling` as modified.
- Remove ignored generated output: `git clean -fdX components` and `git -C tooling clean -fdX`, plus `CommunityToolkit.AllComponents.slnx` and your nupkg/log output.
- If a script aborted midway, remove the leftover template install: `dotnet new uninstall <repo>\tooling\ProjectHeads\SingleComponent`.
