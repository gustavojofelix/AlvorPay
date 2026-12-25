// Starts Nx with an upper-case drive letter.
// Windows terminals, such as the one in VS Code, can open as "c:\" instead of "C:\". Node then loads
// Vitest twice, under both spellings, and every test fails with "Vitest failed to find the runner".
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const upperCaseDrive = (path) => path.replace(/^[a-z]:/, (drive) => drive.toUpperCase());
const root = upperCaseDrive(fileURLToPath(new URL('..', import.meta.url)));

process.chdir(root);
const { status } = spawnSync(
  process.execPath,
  ['node_modules/nx/dist/bin/nx.js', ...process.argv.slice(2)],
  { cwd: root, stdio: 'inherit', env: { ...process.env, PWD: root, INIT_CWD: root } },
);
process.exit(status ?? 1);
