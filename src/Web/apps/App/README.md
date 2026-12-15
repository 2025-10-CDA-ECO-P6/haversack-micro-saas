# App

An Angular front end over the API.
The app itself is what the Angular CLI's `ng new` writes (standalone components, routing, CSS,
no server-side rendering, Vitest); this folder adds the wiring around it.

## Create the app

The folder starts with the wiring only: scaffold.json names the CLI, the version it is pinned to
and its arguments, and overlay/ holds what is laid over the CLI's starter. From the project root:

```bash
dotnet cleanarch add web-app --name App
```

`bootstrap` runs the same step. It needs the network once, to fetch the CLI. It writes the starter,
lays the overlay over it, merges the package settings of scaffold.json into its `package.json`,
moves an `@types/node` the CLI declares to the major of `src/Web/.node-version`, pins every
dependency to the version installed, removes scaffold.json and overlay/, then runs `pnpm install`
and `pnpm api` in `src/Web`. Commit the app with `src/Web/pnpm-lock.yaml`: from then
on `pnpm install --frozen-lockfile`, CI and the image build use exactly those versions, and the step
leaves the app alone.

What the template adds to the CLI's starter, and nothing else; no file the CLI writes is replaced:

- `proxy.conf.json`, which `ng serve` reads through angular.json: `/api` and `/health` relayed to
  the API at <http://localhost:5187>, so the browser talks to a single origin and the API keeps CORS
  closed;
- in angular.json: the build output in the app's dist folder, that proxy, port 4200, and production
  styles without inlined critical CSS, whose `onload` handler the Content-Security-Policy refuses;
- in `tsconfig.json`: `allowImportingTsExtensions` with `noEmit`, since the workspace packages export
  their TypeScript sources and import each other by `.ts` path (the Angular builder emits through its
  own bundler either way), and `rewriteRelativeImportExtensions`, since `ng test` compiles with
  emitting on and refuses the first option without it;
- in `package.json`: the name `app`, which `pnpm --filter` takes, the dependency
  `@haversack/api-client` (`workspace:*`), the client generated from the API in
  `src/Web/packages/api-client`, a `dev` script and a `test` script that runs once instead of
  watching, so `pnpm build` and `pnpm test` in `src/Web` include the app. The CLI writes no linter;
  `ng add angular-eslint` adds one and its `lint` script.

## Calling the API and signing in

The pages are the CLI's starter: the screens are yours to write. The client is typed from the API's
OpenAPI document, and `pnpm api` in `src/Web` regenerates it when the API changes.

A browser keeps the access token in memory and leaves the refresh token to an `HttpOnly` cookie the
API sets in cookie mode. `createBrowserSession` holds the token, `sessionMiddleware` sends it,
asks for cookie mode on the sign-in paths and refreshes once on a `401`; call `refresh()` at start,
since a reload loses the token and the cookie brings it back:

```ts
import { createApiClient, createBrowserSession, sessionMiddleware, unwrap } from '@haversack/api-client';

export const session = createBrowserSession();
export const api = createApiClient({ middleware: [sessionMiddleware(session)] });

await session.refresh();

const answer = await unwrap(api.POST('/api/v1/auth/login', { body: { email, password } }));

if (answer.status === 'twoFactorRequired') {
  // ask for the code, then POST /api/v1/auth/login/two-factor with answer.challengeToken
} else {
  session.signedIn(answer.tokens);
}

const me = await unwrap(api.GET('/api/v1/auth/me'));
```

`unwrap` throws an `ApiError` whose `fieldErrors` are the problem document's `errors`, ready to show
beside the form's fields; `session.signOut()` ends the session and clears the cookie.

### The pages the mailed links open

Password-reset and email-change mails link to pages this app does not have yet. Add
`/reset-password` and `/confirm-email-change` as the contract in `docs/features/accounts.md`
("The pages the mailed links open") describes, then point `PasswordReset:ResetPasswordUrl` and
`EmailChange:ConfirmEmailChangeUrl` at this app's origin. The registration mail carries a code
rather than a link: a registration page asks for it and posts it with the `registrationId` that
`register` answered, as the same contract describes.

## Run it

With the API running (`dotnet cleanarch run` at the project root), from `src/Web`:

```bash
pnpm --filter app dev
```

Under Compose, from the project root with the stack's `.env` in place, `docker compose up --build
--wait` serves the build through nginx on <http://localhost:4200>, or on the port
`WEB_APP_HOST_PORT` sets.

| File | What it is |
|---|---|
| `nginx.conf` | the server: the page security headers, caching, the `index.html` fallback, the `/api/` and `/health` relay; its Content-Security-Policy takes scripts from the app's origin only, and styles from it or inline, since Angular inserts each component's styles as a `<style>` element when the page runs |
| `Dockerfile` | the image, built from `src/Web` with the workspace lockfile |
| `compose.yml` | the `web-app` service |

## Join the stack

`docker compose up` starts the app once `docker-compose.yml` includes it and `.env.example` names
its port, two of the lines listed under "Joining a project generated without one" below.

Removing the app is deleting this folder, its `include:` line and its port in `.env.example`, then
running `pnpm install` in `src/Web`.

## Joining a project generated without one

A project whose workspace holds other apps takes this one later, at the project root:

```bash
dotnet new cleanarch-webapp -n App --framework <framework> --scope haversack
dotnet cleanarch add web-app --name App --framework <framework>
```

`src/Web/README.md` gives the first app's command, with the workspace. The lines `--web` writes for
this app in files the item template cannot edit are listed below, each placed by the lines it goes
beside. The command makes them all, leaves those in place already, or makes none when one of those
lines is not found exactly once, then records the app in `cleanarch.json`.

The edits:

- in `docker-compose.yml`, after the line:

  ```yaml
  include:
  ```

  add:

  ```yaml
    - path: src/Web/apps/App/compose.yml
  ```

- in `.env.example`, after the line:

  ```bash
  # Web apps, loopback only: one port per app, named after its folder.
  ```

  add:

  ```bash
  WEB_APP_HOST_PORT=4200
  ```
