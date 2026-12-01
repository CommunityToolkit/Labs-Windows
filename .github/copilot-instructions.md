# Copilot instructions: Windows Community Toolkit Labs

Experimental Toolkit components live in `components/<Name>/{src,samples,tests}`. All build, sample-app and packaging infrastructure (MultiTarget system, heads, scripts, `ctk-component` template, generators) comes from the `tooling/` git submodule (CommunityToolkit/Tooling-Windows-Submodule), wired up by the root `Directory.Build.props`. Never edit `tooling/` from this repo: changes belong in the tooling repo. If `tooling/` is empty run `git submodule update --init --recursive`; nothing builds without it.

## Tooling instructions (not auto-loaded: Copilot only reads `.github` at the repo root)
They are in `tooling/.github/`. Read `copilot-instructions.md` there once for its Never list and code conventions, but ignore its "Layout assumption" and `Commands` sections and the `validate-in-consumer-layout` skill: they are about developing tooling itself. This repo already is the consumer layout and builds in place. Then read, when relevant:
- `instructions/multitarget.instructions.md`: before editing a `MultiTarget.props`, `Dependencies.props`, `#if WINUI*`/`IsUwp`/`IsWinAppSdk` conditions or choosing `-MultiTargets`/`-winui`.
- `instructions/dotnet-templates.instructions.md`: before adding or renaming a component, sample markdown or `tests/*.projitems`.
- `instructions/powershell-scripts.instructions.md`: before running any `tooling/*.ps1`.

Component-specific rules (packaging, packed generators) are in `.github/instructions/components.instructions.md`. Use the `validate-labs-change` skill to build and test a change the way CI does.

## Build strictness differs by configuration
- Only `Release` sets `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` (e.g. a missing license header, `IDE0073`, breaks Release); nullable warnings are errors in every configuration. A passing Debug build says nothing about CI: validate with `-p:Configuration=Release`.
- Deliberately *not* errors in Release (root `Directory.Build.props`): `CS1591`/`CS1574` (Labs has no XML-doc requirement), `TKSMPL0013`/`TKSMPL0014` (underdeveloped samples), `CS0419`/`CS1570`, `NU1901`-`NU1904`. Fix other warnings in code; a `NoWarn` must be project-scoped with a comment saying why.

## Running scripts here
- Run `tooling/*.ps1` from the repo root with explicit arguments and `-Launch $false`. Do not run `GenerateAllSolution.bat` or a component's `OpenSolution.bat`: they open Visual Studio, and the former defaults to `all` MultiTargets, which needs the `uno-check` workloads.
- After any entry script `git status` shows the `tooling` submodule modified (it rewrites the tracked `MultiTarget/EnabledMultiTargets.props`, committed default `wasm;wasdk`): reset it with `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`.
- `uwp` and `wasdk` share the same TFM, so their `bin`/`obj` collide: after switching between those legs in the same tree, delete `bin`/`obj` of the components and `tooling/ProjectHeads` (stale output fails with e.g. `APPX1101`).
- Builds need long paths (Windows `LongPathsEnabled` and `git config --system core.longpaths true`); use a short checkout root if `obj`/`heads` paths overflow.
- Use the SDK pinned in `global.json`, not the ReadMe's version list.

## CI behavior that is easy to misread (`.github/workflows/build.yml`)
- Components are selected by `Get-Changed-Components.ps1` + `Filter-Supported-Components.ps1`, diffing against the previous push (`github.event.before`), not `main`. A change outside `components/` (root props, workflow, a `tooling` pointer bump) builds everything. A matrix leg with no buildable component skips its build and test steps and still passes.
- CI runs `wasdk` component tests but no UWP component tests (the all-components `uwp` head imports none; they only run from a per-component solution), and never builds the generator test projects. The build matrix has no `netstandard` leg: `Extensions.DependencyInjection` and `AppServices`' netstandard TFM are first compiled by the `package` job.
- `wasm-linux` builds the all-components wasm head on Ubuntu in Debug on every PR, so a wasm-capable component must compile with case-sensitive paths regardless of which leg you validated.
- `Xaml-Style-Check` runs `ApplyXamlStyling.ps1 -Passive` (Windows PowerShell 5.1) over every `.xaml` including `tooling/`. Run `./ApplyXamlStyling.ps1` (changed files) before committing XAML.

## Do not re-introduce
The tooling Never list already bans Uno on WinUI 2, legacy UWP and `MSBuild.Sdk.Extras`. Here that also means no `IsUno` + `WinUIMajorVersion == '2'` blocks or `Uno.UI` package references: Uno means `Uno.WinUI`. (The `Uno.UI` assembly *name* handled by the `DependencyPropertyGenerator` generator and tests is correct.)
