# Unity CI setup

AnimaLife uses GameCI with Unity 2022.3.62f1. The repository workflows cannot read
or validate the contents of GitHub Actions secrets before Unity attempts activation.

## Unity Personal license

For the Personal-license route documented by GameCI:

1. Sign in to Unity Hub using the Unity account intended for CI.
2. In Unity Hub, open Preferences/Settings → Licenses and activate a Personal license.
3. Locate the generated `.ulf` file. On Windows, GameCI documents the usual location as
   `C:\\ProgramData\\Unity\\Unity_lic.ulf`.
4. In the GitHub repository, open Settings → Secrets and variables → Actions.
5. Set `UNITY_LICENSE` to the **entire text contents** of that `.ulf` file, not its
   filename, path, or a screenshot.
6. Set `UNITY_EMAIL` and `UNITY_PASSWORD` to the credentials for the same Unity account.

Do not paste license contents or account credentials into issues, commits, chat messages,
or source files. Do not replace a secret with a placeholder value.

## Interpreting the activation error

The message `No valid license activation strategy could be determined` means GameCI
did not detect a usable activation method in the environment supplied to that job.
For this repository's Personal-license workflow, verify the three secret names and
their contents. GitHub masks secret values and does not provide a way for this project
to read them back.

A later error after activation begins is a different problem; inspect the full failed
job log before changing the workflow or regenerating a license.

## CI status policy

- `queued` / `in_progress` means the check has not finished.
- `failure` means the check did not pass; inspect its job log.
- Only `success` counts as a passing build or test run.
- A successful compilation does not by itself mean the game is playable; scenes,
  player settings, gameplay and a tested artifact are separate acceptance criteria.
