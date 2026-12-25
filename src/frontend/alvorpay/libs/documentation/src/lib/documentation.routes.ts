import { Routes } from '@angular/router';
import { ArticlePage } from './article-page/article-page';
import { DOCUMENTATION_PAGES } from './content/pages';

export const DOCUMENTATION_ROUTES: Routes = DOCUMENTATION_PAGES.map((page, index) => ({
  path: page.path.slice(1),
  component: ArticlePage,
  data: {
    page,
    previous: DOCUMENTATION_PAGES[index - 1],
    next: DOCUMENTATION_PAGES[index + 1],
  },
}));
