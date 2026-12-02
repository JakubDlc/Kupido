import { Route, Routes } from '@angular/router';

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
  placeholder('login', 'Anmelden'),
  placeholder('register', 'Registrieren'),
  placeholder('profile', 'Profil'),
  placeholder('my-listings', 'Meine Inserate'),
  placeholder('listings/create', 'Inserat erstellen'),
  placeholder('listings/:id/edit', 'Inserat bearbeiten'),
  placeholder('listings/:id', 'Inserat'),
  placeholder('messages/:id', 'Konversation'),
  placeholder('messages', 'Nachrichten'),
  placeholder('favorites', 'Merkliste'),
  {
    path: '**',
    title: 'Seite nicht gefunden | Kupido',
    loadComponent: () => import('./features/not-found/not-found').then(m => m.NotFound),
  },
];
