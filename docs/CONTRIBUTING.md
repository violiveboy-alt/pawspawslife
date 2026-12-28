# Contributing to AnimaLife

## Workflow
- Work on feature/<short-name> branches from develop.
- Keep main releasable; merge tested work from develop.
- Use focused Conventional Commit prefixes: feat, fix, docs, test, refactor, chore.
- Open a pull request with summary, testing evidence and screenshots for visual changes.

## Code guidelines
- Keep domain rules independent of UnityEngine.
- Prefer small types with one responsibility.
- Inject clock, random source and storage dependencies.
- Use stable IDs for persistent content.
- Validate external input at boundaries.
- Avoid hidden global state and scene-wide object searches.
- Keep source files focused and generally below 400 lines.

## Assets and repository hygiene
- Do not commit Library, Temp, Obj, Logs, Build or local IDE state.
- Use Git LFS for large binary art/audio/model assets according to .gitattributes.
- Never commit API keys, Unity credentials, license files or local secrets.
- Keep generated build artifacts in Actions artifacts/releases, not source folders.

## Pull request checklist
- [ ] Scope and acceptance criteria are clear.
- [ ] Tests added or updated.
- [ ] EditMode/PlayMode tests run where applicable.
- [ ] No credentials or machine-specific files included.
- [ ] Documentation updated.
- [ ] CI result inspected; failures explained.
