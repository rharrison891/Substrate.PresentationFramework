# Verification review

This report records an earlier archive review. See the [current verification and release guide](docs/RELEASE.md) for the scripts in this repository.

The supplied archive predates the latest GitHub workflow changes: it contains verify.yml but not publish.yml. Apply the changed-files ZIP over your current solution root; do not replace your current repository or publishing workflow.

## Changes
- Retained existing regression checks; separated deterministic generation from per-file freshness, normalized only line endings, and added first-difference diagnostics. The supplied DefaultStyles.xaml had an incorrectly indented final closing Style tag compared with the emitter; corrected that whitespace only. No regeneration of control source was attempted.
- Seven named built-in palettes are required, additional palettes are permitted only with matching resource keys/types. All 48 existing keys are required, including theme metadata. WPF loader checks now include Default and metadata.
- Added navigation history, parameter and veto regression coverage.
- Quoted the MSBuild switch in verify.ps1; suppressed only CS1591 (XML documentation remains enabled); excluded IDE and package output folders from staged generator validation.
- The checked-in generated files remain subject to strict freshness checks apart from newline normalization. Reference pack differences may still cause real drift; if so, compare the reported first differing line and reference pack versions before regenerating.

## Verification and limitations
Static inspection only: this environment has no dotnet executable or Windows WPF runtime. Run `./scripts/verify.ps1` on Windows and then a new GitHub run. Existing WPF tests remain intact; their window and animation behavior on hosted runners is not yet confirmed. The prior interactive animation/navigation suites were not present as standalone automated test sources in this archive; full porting and package-content validation remain follow-up work. The existing publish workflow should remain in your live repository; run its dry run after verification passes. No NuGet publication was performed.
