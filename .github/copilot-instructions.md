# Copilot instructions: Windows Community Toolkit Labs

Experimental Toolkit components live in `components/<Name>/{src,samples,tests}`. The build, sample-app and test infrastructure (MultiTarget system, heads, scripts, `ctk-component` template) comes from the `tooling/` git submodule (CommunityToolkit/Tooling-Windows-Submodule); this repo supplies the consumer layout (root `Directory.Build.props`) and the packaging policy. Never edit `tooling/` from here: change it in the tooling repo. If `tooling/` is empty run `git submodule update --init --recursive`; components cannot be built without it.

## Tooling instructions (not auto-loaded: Copilot only reads `.github` at the repo root)
They are in `tooling/.github/`. Read `copilot-instructions.md` there once for its Never list and code conventions; ignore its "Layout assumption" section, its tooling-solution commands and the `validate-in-consumer-layout` skill, which are about developing tooling itself: this repo already is the consumer layout and builds in place. Then read, when relevant:
- `instructions/multitarget.instructions.md`: before editing a `MultiTarget.props`, `Dependencies.props`, `#if WINUI*`/`IsUwp`/`IsWinAppSdk` conditions or choosing `-MultiTargets`/`-winui`.
- `instructions/dotnet-templates.instructions.md`: before adding or renaming a component, sample markdown or `tests/*.projitems`.
- `instructions/powershell-scripts.instructions.md`: before running any `tooling/*.ps1`.

Component rules (packaging, packed generators) are in `.github/instructions/components.instructions.md`. Use the `validate-labs-change` skill to build and test a change the way CI does.

## Build strictness differs by configuration
- Only `Release` sets `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` (e.g. a missing license header, `IDE0073`, breaks Release); nullable warnings are errors in every configuration. A passing Debug build says nothing about CI: validate with `-p:Configuration=Release`.
- Root `Directory.Build.props` defines `ToolkitMarkdownTextBlockSourceProject` (the `Toolkit*SourceProject` props tell tooling's heads to use a local component project instead of its NuGet package): the Uno heads use the local `MarkdownTextBlock` to render docs, so the Uno heads depend on that component building.
- Deliberately *not* errors in Release (root `Directory.Build.props`): `CS1591`/`CS1574` (Labs has no XML-doc requirement), `TKSMPL0013`/`TKSMPL0014` (underdeveloped samples), `CS0419`/`CS1570`, `NU1901`-`NU1904`. Fix other warnings in code rather than adding suppressions.
- Component `src` projects are `IsAotCompatible` on every non-netstandard TFM (all net10.0 now, tooling props), so trim/AOT analyzer warnings are Release errors too.

## Running scripts here
- Run `tooling/*.ps1` from the repo root. Pass `-Launch $false` to the `Generate*` scripts and use explicit arguments. Do not run `GenerateAllSolution.bat` or a component's `OpenSolution.bat`: they open Visual Studio, and the former defaults to `all` MultiTargets, which needs the `uno-check` workloads.
- Entry scripts leave the `tooling` submodule dirty (`MultiTarget/EnabledMultiTargets.props`): never stage `tooling`; reset with `git -C tooling checkout -- MultiTarget/EnabledMultiTargets.props`.
- Switching between `uwp` and `wasdk` in place collides in the shared-TFM `bin`/`obj` (e.g. `APPX1101`): delete the build outputs of `components` and `tooling` first.
- Builds need long paths (Windows `LongPathsEnabled`); use a short checkout root if `obj`/`heads` paths overflow.
- Use the SDK selected by `global.json`, not the ReadMe's version list.

## CI behavior that is easy to misread (`.github/workflows/build.yml`)
- Components are selected by `Get-Changed-Components.ps1` + `Filter-Supported-Components.ps1`. Follow-up pushes to a PR diff against the previous push (`github.event.before`), not `main`, so earlier commits' components are not re-validated; an empty diff or any change outside `components/` (root props, workflow, a `tooling` pointer bump) builds everything. A matrix leg with no buildable component skips its build and test steps and still passes.
- CI runs `wasdk` component tests but no UWP component tests (the all-components `uwp` head imports none; they only run from a per-component solution), and never builds the standalone generator test projects under `components/`. The build matrix has no `netstandard` leg: `Extensions.DependencyInjection` and `AppServices`' netstandard TFM are first compiled by the `package` job.
- The `package` job packs once per UI framework (`ui: [none, uwp, winui, uno]`, `-UIFramework` in `Filter-Supported-Components.ps1` and `Build-Toolkit-Components.ps1`), and a package never mixes frameworks: `CommunityToolkit.Labs.Uwp.*`, `.WinUI.*` and `.Uno.*` (`none` is the netstandard-only components). Packing `-MultiTargets all -WinUIMajorVersion 3` throws. Only the `uno` leg installs workloads (the mobile TFMs); the artifacts of the `sign` and `release` jobs are keyed on the same `matrix.ui`. In the `build` job, `wasm` installs the `wasm-tools` workload (`dotnet workload install` from the repo root, not uno-check: the Uno.Sdk WASM head requires it) and builds from a `subst` drive, since the head's `wwwroot/package_<hash>/` files go past MAX_PATH; `wasm-linux` installs it too.
- `wasm-linux` builds the all-components wasm head on Ubuntu in Debug on every PR, so a wasm-capable component must compile with case-sensitive paths regardless of which leg you validated.
- `Xaml-Style-Check` runs `ApplyXamlStyling.ps1 -Passive` (Windows PowerShell 5.1) over every `.xaml` including `tooling/`. Run `./ApplyXamlStyling.ps1` before committing XAML.

## Do not re-introduce
The tooling Never list already bans Uno on WinUI 2, legacy UWP, `MSBuild.Sdk.Extras`, mixing TFMs of different UI frameworks in one package and the `_._` placeholder `lib` folders (and `EnableXamlCompilerMismatchedTfmUnoWorkaround`) that used to hide it. Here that also means no `IsUno` + `WinUIMajorVersion == '2'` blocks or `Uno.UI` package references: Uno means `Uno.WinUI`. (`Uno.UI` as an assembly *name* in the `DependencyPropertyGenerator` tests is intentional: `Uno.WinUI` still ships `Uno.UI.dll`.)
