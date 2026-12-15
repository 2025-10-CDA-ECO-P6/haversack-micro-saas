# Haversack

## What it is

Replace this paragraph with what your product does, for whom, and what it is not.

Replace this line with the links your team owns: the build status, the environments, the issue tracker.

This project is a .NET 10 HTTP API on Clean Architecture, with PostgreSQL through EF Core, a problem
document on every failure, and settings validated at start.
Callers sign in with local accounts: rotating refresh tokens, two-factor and passkeys.
This project's code lives in four layers under `src/`, mirrored under `tests/`;
[project layout](docs/reference/project-layout.md) says where a file goes.
The web apps live in the pnpm workspace `src/Web`.
[The overview](docs/getting-started/overview.md) lists what it contains and the options it was
generated with.

## Run it

You need the .NET SDK `global.json` pins and Docker with Compose v2.
The web workspace also needs Node.js and pnpm (`npm install --global corepack`, then `corepack enable`).

```bash
dotnet tool restore                     # once, right after generating, online
dotnet cleanarch bootstrap              # once, right after generating, online; commit what it writes
cp .env.example .env
docker compose up -d --build --wait
```

| Service | Address |
|---|---|
| API | <http://localhost:8080> |
| Scalar, the OpenAPI UI | <http://localhost:8080/scalar/v1> |
| Mailpit | <http://localhost:8025> |
| Web app | <http://localhost:4200> |

[First run](docs/getting-started/first-run.md) continues from there: running on the host, a first call
to the API, the tests and a first feature.

## Everyday commands

```bash
dotnet cleanarch test --no-integration   # the tests that need no Docker
dotnet cleanarch verify                  # the whole gate, Docker needed
dotnet cleanarch help                    # every command and its options
dotnet cleanarch help verify             # one command alone
docker compose down                      # stop the stack
```

## Documentation

- [The documentation index](docs/README.md): every page, by what you are doing.
- [AGENTS.md](AGENTS.md): how to work in this repository, for people and coding agents alike: the
  commands, where code goes, what done means.
- [CONTRIBUTING.md](CONTRIBUTING.md): the pull request rules, and where each rule of this project lives.
- [SECURITY.md](SECURITY.md): what this project protects, and what a deployment must still do.

## Licence

This project ships without a licence. Add a licence file at the root before publishing it.
