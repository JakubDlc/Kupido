import { Route, Routes } from '@angular/router';
import { authGuard } from './features/auth/auth.guard';
import { developmentRoutes } from './dev.routes';

function placeholder(path: string, heading: string): Route {
  return {
    path,
    title: `${heading} | Kupido`,
    data: { heading },
    loadComponent: () => import('./features/placeholder/placeholder').then(m => m.Placeholder),
  };
}

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'Kupido',
    loadComponent: () => import('./features/home/home').then(m => m.Home),
  },
  {
    path: 'login',
    title: 'Anmelden | Kupido',
    loadComponent: () => import('./features/auth/login').then(m => m.Login),
  },
  {
    path: 'register',
    title: 'Registrieren | Kupido',
    loadComponent: () => import('./features/auth/register').then(m => m.Register),
  },
  { ...placeholder('profile', 'Profil'), canActivate: [authGuard] },
  { ...placeholder('my-listings', 'Meine Inserate'), canActivate: [authGuard] },
  { ...placeholder('listings/create', 'Inserat erstellen'), canActivate: [authGuard] },
  { ...placeholder('listings/:id/edit', 'Inserat bearbeiten'), canActivate: [authGuard] },
  { ...placeholder('listings/:id', 'Inserat'), canActivate: [authGuard] },
  { ...placeholder('messages/:id', 'Konversation'), canActivate: [authGuard] },
  { ...placeholder('messages', 'Nachrichten'), canActivate: [authGuard] },
  { ...placeholder('favorites', 'Merkliste'), canActivate: [authGuard] },
  ...developmentRoutes,
  {
    path: '**',
    title: 'Seite nicht gefunden | Kupido',
    loadComponent: () => import('./features/not-found/not-found').then(m => m.NotFound),
  },
];
