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
  { path: 'profile', title: 'Profil | Kupido', loadComponent: () => import('./features/profile/profile-page').then(m => m.ProfilePage), canActivate: [authGuard] },
  { path: 'my-listings', title: 'Meine Inserate | Kupido', loadComponent: () => import('./features/profile/my-listings-page').then(m => m.MyListingsPage), canActivate: [authGuard] },
  {
    path: 'listings/create',
    title: 'Inserat erstellen | Kupido',
    loadComponent: () => import('./features/listings/listing-create-page').then(m => m.ListingCreatePage),
    canActivate: [authGuard],
  },
  { ...placeholder('listings/:id/edit', 'Inserat bearbeiten'), canActivate: [authGuard] },
  {
    path: 'listings/:id',
    title: 'Inserat | Kupido',
    loadComponent: () => import('./features/listings/listing-detail-page').then(m => m.ListingDetailPage),
  },
  { path: 'messages/:id', title: 'Konversation | Kupido', loadComponent: () => import('./features/messages/conversation-page').then(m => m.ConversationPage), canActivate: [authGuard] },
  { path: 'messages', title: 'Nachrichten | Kupido', loadComponent: () => import('./features/messages/inbox-page').then(m => m.InboxPage), canActivate: [authGuard] },
  { path: 'favorites', title: 'Merkliste | Kupido', loadComponent: () => import('./features/favorites/favorites-page').then(m => m.FavoritesPage), canActivate: [authGuard] },
  ...developmentRoutes,
  {
    path: '**',
    title: 'Seite nicht gefunden | Kupido',
    loadComponent: () => import('./features/not-found/not-found').then(m => m.NotFound),
  },
];
