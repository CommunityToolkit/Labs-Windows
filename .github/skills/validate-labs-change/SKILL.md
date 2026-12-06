---
name: validate-labs-change
description: Build, test and pack a change to a Labs component, root props, CI workflow or the tooling submodule pointer the way CI does, for the uwp (WinUI 2), wasdk and wasm (WinUI 3) legs, plus the generator tests CI never runs and CI's XAML style check. Use before declaring any change under components/, Directory.Build.props/targets, Windows.Toolkit.Common.props, global.json or .github/workflows done. Scripts run in place from the repo root; this skill lists what they dirty and how to clean it.
---

# Validate a Labs change

Run everything from the repo root (the scripts use `./tooling/...` relative to the current directory). The examples are smoke checks for the legs your change can affect, not the full CI matrix (which also has `wpf`, `linuxgtk`, `macos`, `ios`, `android`).

## Prerequisites
- `tooling/` initialized, `dotnet tool restore` done, Visual Studio MSBuild (`...\MSBuild\Current\Bin\amd64`) on `PATH` (otherwise `GenerateSingleSolution.ps1` blocks on a keypress prompt), `vstest.console.exe` from `Common7\IDE\CommonExtensions\Microsoft\TestWindow\`.
- `macos`, `ios` and `android` need Uno workloads (CI: `dotnet tool run uno-check --ci --fix --non-interactive --target <leg>`; `--fix` installs machine-wide, so don't run it unprompted). uno-check ignores `global.json` and targets the newest installed SDK, so with a newer SDK installed the pinned one may still lack the workloads.
- `wasm` needs the `wasm-tools` workload (`dotnet workload install wasm-tools`, run from the repo root so it lands in the SDK band pinned by `global.json`; machine-wide, so don't run it unprompted). Its Uno head deploys files past MAX_PATH from a long checkout path: build the wasm leg from a drive mapped with `subst X: <repo root>` (not for the Windows heads).
- Record `git status` (including `tooling`) before you start, so you only restore what this run changed.

## 1. Pick what to build
- Components touched by your commits: `./tooling/Get-Changed-Components.ps1 origin/main HEAD` (committed changes only; a benign `couldn't find remote ref origin/main` on stderr is not a failure). It returns `all` when anything outside `components/` changed or nothing under it did.
- Which of them a leg can build, and always do this for `all`: `$c = ./tooling/MultiTarget/Filter-Supported-Components.ps1 -Components A,B -MultiTargets uwp -WinUIMajorVersion 2` (CI's `package` job uses `-MultiTargets all -UIFramework <leg>`). Pass the result as `-Components $c` below. Unfiltered `all` generates test imports for components the leg does not support (e.g. `RivePlayer` in the `wasdk` test head) and breaks the build; CI always filters.
- A root/props/workflow/pointer change affects every component, so filter `all` per leg, and also pack `Extensions.DependencyInjection` and `AppServices` (step 4).

## 2. Build a leg (repeat per leg)
```powershell
# legs: -MultiTargets uwp -WinUIMajorVersion 2 | wasdk ... 3 | wasm ... 3; Adorners supports all three
./tooling/GenerateAllSolution.ps1 -MultiTargets uwp -Components Adorners -WinUIMajorVersion 2 -Launch $false
msbuild.exe CommunityToolkit.AllComponents.slnx /restore /nowarn:MSB4011 -p:Configuration=Release /m
```
- The generator exits 0 and writes a `.slnx` even when `-Components` was misspelled or unsupported for the leg (tooling projects only, 7 of them). Before building, confirm an `Add component ...` line and a project count above 7. `GenerateSingleSolution.ps1` also exits 0 on its own errors.
- `/nowarn:MSB4011` matches CI (component csprojs import `Directory.Build.props` explicitly).
- CI runs generation under `powershell -version 5.1`; use it too if a script behaves differently under `pwsh`.
- Local approximation of `wasm-linux`: after a default `GenerateAllSolution.ps1 -Launch $false`, `dotnet build tooling/ProjectHeads/AllComponents/Wasm /r /p:UnoSourceGeneratorUseGenerationHost=true /p:UnoSourceGeneratorUseGenerationController=false`. Windows cannot catch the case-sensitivity problems that job exists for.

## 3. Run tests
- UWP component tests need the component's own solution, because the all-components `Tests.Uwp` head reports "No test is available". Only components whose `tests/*.projitems` contain `Compile` items have head tests:
  ```powershell
  ./tooling/ProjectHeads/GenerateSingleSampleHeads.ps1 -MultiTargets uwp -winui 2 -componentPath (Resolve-Path .\components\Shimmer).Path -Launch $false
  msbuild.exe components\Shimmer\Shimmer.slnx /restore /nowarn:MSB4011 -p:Configuration=Release /m
  vstest.console.exe (Get-ChildItem components\Shimmer\heads -Recurse -Filter Shimmer.Tests.Uwp.build.appxrecipe).FullName /Framework:FrameworkUap10
  ```
- WinAppSdk tests: same flow with `-MultiTargets wasdk -winui 3` and `Tests.Wasdk` (CI runs them from the all-components head); they need the .NET runtime matching the test head's TFM, otherwise the host will not launch.
- Generator tests (CI never runs them): enable the MultiTarget their TFM needs, test, then clean up (step 6):
  ```powershell
  ./tooling/MultiTarget/UseTargetFrameworks.ps1 -MultiTargets uwp,netstandard
  dotnet test components\DependencyPropertyGenerator\CommunityToolkit.DependencyPropertyGenerator.Tests -c Release
  dotnet test components\AppServices\AppServices.SourceGenerators.Tests -c Release
  ```
  (From outside PowerShell use `-Command`, not `-File`, so the array binds.)

## 4. Pack
```powershell
New-Item -ItemType Directory -Force artifacts\nupkg | Out-Null
./tooling/Build-Toolkit-Components.ps1 -MultiTargets uwp -Components Shimmer -WinUIMajorVersion 2 -PreviewVersion pull-1.2 -NupkgOutput artifacts\nupkg -Release
```
The output directory must exist, and the script ignores MSBuild exit codes: confirm a new `CommunityToolkit.Labs.Uwp.Controls.Shimmer.<Major>.<Minor>.<yyMMdd>-pull-1.2.nupkg`. CI packs once per UI framework, `-UIFramework none|uwp|winui|uno`, each with its own packages (`CommunityToolkit.Labs.Uwp.*`, `.WinUI.*`, `.Uno.*`); `-MultiTargets all -WinUIMajorVersion 3` throws because it spans `winui` and `uno`. The `uno` set needs the mobile workloads, or `-ExcludeMultiTargets android,ios,macos`. Check a package with `./tooling/Test-Toolkit-Package.ps1 -Path artifacts\nupkg -PackageId <id> -LibFolders <folders>`. netstandard libraries are only compiled by this step, and a plain `-MultiTargets uwp` run skips them: use `-Components AppServices -UIFramework uwp` and `-Components Extensions.DependencyInjection -UIFramework none`.

## 5. XAML style
`./ApplyXamlStyling.ps1` formats uncommitted files from `git status`; `-Main` checks the committed diff against `origin/main`. CI runs `-Passive` over all `.xaml`, skipping only `bin`/`obj`, so delete generated `components\*\heads` (step 6) before running it.

## 6. Clean up
Remove only what this run created:
- `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`, unless your change intentionally moved the `tooling` pointer: then only the pointer may differ.
- Generated files: `CommunityToolkit.AllComponents.slnx`, `components\*\*.slnx`, `components\*\heads`, `tooling\MultiTarget\Generated`, `artifacts`, and the `bin`/`obj` folders under `components` and `tooling`. Don't use a blanket `git clean -fdX`: it also deletes ignored files such as `*.user`.
- If a script aborted midway, remove the leftover template install: `dotnet new uninstall <repo>\tooling\ProjectHeads\SingleComponent`.
