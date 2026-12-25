# AlvorPay frontend

Nx workspace with Angular 22. [Frontend architecture](../../../docs/frontend/frontend-architecture.md) explains the structure and rules.

You need Node 24.15 or later and npm 11.

```shell
npm ci
npm start
```

Open <http://localhost:4200>. Sign in with any email and password: the data is invented and nothing is sent. The address `recusado@exemplo.co.mz` shows a refused sign-in. Every component is at <http://localhost:4200/design-system>.

The developer portal starts with `npm run start:developer`, at <http://localhost:4201>. Its documentation needs no sign-in.

The admin portal starts with `npm run start:admin`, at <http://localhost:4202>.

| Command                   | Does                                               |
| ------------------------- | -------------------------------------------------- |
| `npm run build`           | Builds the four applications for production        |
| `npm test`                | Runs the unit tests                                |
| `npm run lint`            | Checks code, templates and library boundaries      |
| `npm run e2e`             | Runs the browser and accessibility tests           |
| `npm run format`          | Formats every file                                 |
| `npm run nx -- <command>` | Runs any Nx command, such as `npm run nx -- graph` |

- **Browser tests** download their browsers on the first run, which takes a few minutes. To use an installed Chrome, set `PLAYWRIGHT_CHANNEL=chrome`.
- **On Windows**, use these scripts instead of `npx nx`. If the terminal opened as `c:\` in lower case, every test would fail with "Vitest failed to find the runner". `tools/nx.mjs` corrects it.
- **Install scripts** of packages are refused, except the one Nx needs. See `allowScripts` in `package.json` before allowing another.
