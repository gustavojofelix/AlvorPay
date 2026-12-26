import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { Person } from './person';

export interface Merchant {
  readonly id: string;
  readonly name: string;
  readonly owner: Person;
}

/** Who exists in this run. `people.setup.ts` creates them, and Git ignores the folder. */
export interface World {
  readonly staff: Person;
  readonly merchant: Merchant;
  /** Must never see anything of `merchant`. */
  readonly stranger: Merchant;
}

const FOLDER = join(__dirname, '../../../../dist/.playwright/apps/stack-e2e/people');

export function saveWorld(world: World): void {
  mkdirSync(FOLDER, { recursive: true });
  writeFileSync(join(FOLDER, 'world.json'), JSON.stringify(world));
}

export function world(): World {
  return JSON.parse(readFileSync(join(FOLDER, 'world.json'), 'utf8')) as World;
}

/** The file with the session of a person, which Playwright gives to a new browser. */
export const sessionOf = (who: keyof World): string => join(FOLDER, `${who}.json`);
