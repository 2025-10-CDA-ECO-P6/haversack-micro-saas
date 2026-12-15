# Landing

An Angular front end over the API.
The app itself is what the Angular CLI's `ng new --ssr` writes (standalone components, routing, CSS,
server-side rendering on its Express server, Vitest); this folder adds the wiring around it.

## Create the app

The folder starts with the wiring only: scaffold.json names the CLI, the version it is pinned to
and its arguments, and overlay/ holds what is laid over the CLI's starter. From the project root:

```bash
dotnet cleanarch add web-app --name Landing
```

`bootstrap` runs the same step. It needs the network once, to fetch the CLI. It writes the starter,
lays the overlay over it, merges the package settings of scaffold.json into its `package.json`,
moves an `@types/node` the CLI declares to the major of `src/Web/.node-version`, pins every
dependency to the version installed, removes scaffold.json and overlay/, then runs `pnpm install`
and `pnpm api` in `src/Web`. Commit the app with `src/Web/pnpm-lock.yaml`: from then
on `pnpm install --frozen-lockfile`, CI and the image build use exactly those versions, and the step
leaves the app alone.

What the template adds to the CLI's starter, and nothing else:

- `server.ts`, the CLI's Express server, replaced whole since a server is configured nowhere
  else: it relays `/api/` and `/health` to the API (`API_UPSTREAM`, default
  <http://localhost:5187>) through `relayToApi` of `@haversack/api-client/server`, so the
  browser talks to a single origin and the API keeps CORS closed; it sends the page security
  headers, caches a file whose name carries a content hash for a year and revalidates every other,
  and renders each page with a fresh nonce, which its Content-Security-Policy names in `script-src`
  and its `Cache-Control: no-store` keeps from being served twice; with local accounts its relay is
  `serverSessions`, and with an external provider `providerSessions`, which signs people in at the
  provider, each keeping the browser's session as "Calling the API and signing in" below
  describes. The build writes Angular's
  event-dispatch contract inline into the page template, without a nonce, so the server adds to
  `script-src` the SHA-256 of each inline script of that template, computed when it starts;
- `app/app.config.server.ts`, the CLI's, plus `CSP_NONCE` read from the request context, so
  Angular writes the response's nonce on each script it adds while rendering;
- `app/app.routes.server.ts`: every route rendered for each request instead of prerendered at
  build, since a prerendered page cannot carry a response's nonce;
- in angular.json: the build output in the app's dist folder (`dist/browser` and `dist/server`),
  port 8082, and production styles without inlined critical CSS, whose loader script carries no
  nonce. `ng serve` runs `server.ts` too, so `pnpm dev` relays `/api` and `/health` through the
  server's relay, the session included, with no proxy of its own;
- in `tsconfig.json`: `allowImportingTsExtensions` with `noEmit`, since the workspace packages export
  their TypeScript sources and import each other by `.ts` path, and `rewriteRelativeImportExtensions`,
  since `ng test` compiles with emitting on and refuses the first option without it;
- in `package.json`: the name `landing`, the dependency `@haversack/api-client`
  (`workspace:*`), a `dev` script, a `test` script that runs once instead of watching, and `start`,
  which runs the built server, in place of the CLI's `serve:ssr` script. The CLI writes no linter;
  `ng add angular-eslint` adds one and its `lint` script.

The server checks each request's host against `NG_ALLOWED_HOSTS`, Angular's defence against
server-side request forgery, and answers `400` to any other: the image allows `localhost` and
`127.0.0.1`, and a deployment sets the host its users reach.

## Calling the API and signing in

The pages are the CLI's starter: the screens are yours to write. The client is typed from the API's
OpenAPI document, and `pnpm api` in `src/Web` regenerates it when the API changes.

This app's server keeps the session: `serverSessions` of `@haversack/api-client/server` holds
both tokens in the server's memory, or in the `store` it is given, and the browser only the
`__Host-session` cookie it sets (`HttpOnly`, `Secure`, `SameSite=Lax`). The page posts the sign-in
routes through the relay, which keeps the tokens and answers without them, then calls the API with
no token, the server adding it. `serverSessionMiddleware` sends the `X-CSRF: 1` header the server
requires on a call that changes state:

```ts
import { createApiClient, serverSessionMiddleware, unwrap } from '@haversack/api-client';

export const api = createApiClient({ middleware: [serverSessionMiddleware()] });

const answer = await unwrap(api.POST('/api/v1/auth/login', { body: { email, password } }));

if (answer.status === 'twoFactorRequired') {
  // ask for the code, then POST /api/v1/auth/login/two-factor with answer.challengeToken
}

const me = await unwrap(api.GET('/api/v1/auth/me'));
```

A page rendered on the server calls the API from there, with the token of the browser's session:
`server.ts` hands Angular `apiUpstream` and `accessToken` in the request context, which
`inject(REQUEST_CONTEXT)` reads.

`POST /api/v1/auth/logout` through the relay revokes the session and clears the cookie; `unwrap`
throws an `ApiError` whose `fieldErrors` are the problem document's `errors`.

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
pnpm --filter landing dev
```

Under Compose, from the project root with the stack's `.env` in place, `docker compose up --build
--wait` runs the built server on Node at <http://localhost:8082>, or on the port
`WEB_LANDING_HOST_PORT` sets.

| File | What it is |
|---|---|
| `server.ts` | the server: the page security headers, caching, the `/api/` and `/health` relay, and the page rendered with a nonce its Content-Security-Policy names; styles come from the app's origin or inline, since Angular inserts each component's styles as a `<style>` element |
| `Dockerfile` | the image, built from `src/Web` with the workspace lockfile, running the built server on Node as an unprivileged user |
| `compose.yml` | the `web-landing` service |

## Join the stack

`docker compose up` starts the app once `docker-compose.yml` includes it and `.env.example` names
its port, two of the lines listed under "Joining a project generated without one" below.

Removing the app is deleting this folder, its `include:` line and its port in `.env.example`, then
running `pnpm install` in `src/Web`.

## Joining a project generated without one

A project whose workspace holds other apps takes this one later, at the project root:

```bash
dotnet new cleanarch-webapp -n Landing --framework <framework> --scope haversack
dotnet cleanarch add web-app --name Landing --framework <framework>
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
    - path: src/Web/apps/Landing/compose.yml
  ```

- in `.env.example`, after the line:

  ```bash
  # Web apps, loopback only: one port per app, named after its folder.
  ```

  add:

  ```bash
  WEB_LANDING_HOST_PORT=8082
  ```
