# GitHub repository setup and team access

## Create the shared repository

Create one **private** repository named `LibraryERP` under the `Mohammad-Reza006` GitHub account:

1. Open https://github.com/new.
2. Owner: `Mohammad-Reza006`.
3. Repository name: `LibraryERP`.
4. Visibility: Private.
5. Leave “Add a README”, `.gitignore`, and license unchecked. This package already provides those files.
6. Create the repository, then copy its HTTPS URL.

The GitHub repository must be empty before running `publish-to-github.ps1`.

## Publish this local monorepo

From this repository root in PowerShell:

```powershell
.\publish-to-github.ps1 -RemoteUrl "https://github.com/Mohammad-Reza006/LibraryERP.git"
```

The script installs the pinned Python validator dependency, runs repository and Domain static validation, performs the .NET 8 Release build, confirms that the remote has no refs, initializes `main`, creates the initial commit, and pushes without force. It then compares remote `main` with local `HEAD`. It refuses a non-empty remote.

## Invite teammates

After the first push:

1. Open the repository on GitHub.
2. Go to **Settings → Collaborators** (or **Collaborators and teams**, depending on the UI).
3. Invite each teammate using their exact GitHub username or verified email.
4. Give team members **Write** access if they need to push feature branches and open pull requests. Use **Maintain/Admin** only for maintainers who need repository settings.
5. Ask teammates to accept the invitation and clone the repository.

Teammate clone command:

```bash
git clone https://github.com/Mohammad-Reza006/LibraryERP.git
cd LibraryERP
```

## Protect the shared integration branch

After the initial push, configure a branch ruleset for `main`:

- Require a pull request before merging.
- Require at least one approval (preferably another developer for shared Domain changes).
- Require the `validate-and-build` GitHub Actions check.
- Require branches to be up to date before merging.
- Block force pushes and branch deletion.
- Restrict direct pushes to maintainers if practical.

The GitHub connector available to this workspace can inspect repositories and write files/commits once a repository exists, but it does not expose repository creation or collaborator-invitation actions. Therefore the initial empty repository and teammate invitations must be created by the account owner in GitHub's UI.
