import { Routes } from '@angular/router';

export const developmentRoutes: Routes = [{
  path: 'dev/ui',
  title: 'UI-Entwicklungsübersicht | Kupido',
  loadComponent: () => import('./features/ui-preview/ui-preview').then(m => m.UiPreview),
}];
