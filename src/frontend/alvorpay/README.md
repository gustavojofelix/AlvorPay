# AlvorPay frontend

Nx workspace with Angular 22. [Frontend architecture](../../../docs/frontend/frontend-architecture.md) explains the structure and rules.

You need Node 24.15 or later and npm 11.

## With the API

Start the API and worker first, as the [root README](../../../README.md#running-locally) says. Then:

```shell
npm ci
npm start
```

Open <http://localhost:4200>. Accept an invitation, such as the one that `seed-demo` sends, and sign in. Requests to `/api` go to <http://localhost:5080>; set `ALVORPAY_API_URL` when the API runs somewhere else.

## Without the API

```shell
npm start -- --configuration=testing
```

The data is invented and nothing is sent. Open <http://localhost:4200/demo> to be signed in, or sign in with any email and password. The address `recusado@exemplo.co.mz` shows a refused sign-in. Every component is at <http://localhost:4200/design-system>.

## The other applications

The developer portal starts with `npm run start:developer`, at <http://localhost:4201>. Its documentation needs no sign-in.

The admin portal starts with `npm run start:admin`, at <http://localhost:4202>.

The checkout starts with `npm run start:checkout`, at <http://localhost:4203>. It opens the address of a session that the API created. Without the API, use <http://localhost:4203/checkout/demo>. There, the last digits of the phone number choose the result: `001` too little money, `003` lost answer, `005` no result, `007` expired, and any others success. Other sessions open one state directly: `demo-single`, `demo-none`, `demo-closed`, `demo-pending`, `demo-paid`, `demo-failed` and `demo-expired`.

| Command                   | Does                                                                                     |
| ------------------------- | ---------------------------------------------------------------------------------------- |
| `npm run build`           | Builds the four applications for production                                              |
| `npm test`                | Runs the unit tests                                                                      |
| `npm run lint`            | Checks code, templates and library boundaries                                            |
| `npm run e2e`             | Runs the browser and accessibility tests                                                 |
| `npm run e2e:stack`       | Runs the browser tests that need the real API. See [stack-e2e](apps/stack-e2e/README.md) |
| `npm run api:generate`    | Generates the types of the API from `docs/api/openapi.json`                              |
| `npm run format`          | Formats every file                                                                       |
| `npm run nx -- <command>` | Runs any Nx command, such as `npm run nx -- graph`                                       |

- **Browser tests** download their browsers on the first run, which takes a few minutes. To use an installed Chrome, set `PLAYWRIGHT_CHANNEL=chrome`.
- **On Windows**, use these scripts instead of `npx nx`. If the terminal opened as `c:\` in lower case, every test would fail with "Vitest failed to find the runner". `tools/nx.mjs` corrects it.
- **Install scripts** of packages are refused, except the one Nx needs. See `allowScripts` in `package.json` before allowing another.
