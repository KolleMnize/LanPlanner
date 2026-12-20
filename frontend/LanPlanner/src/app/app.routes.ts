import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./features/home/home').then((m) => m.Home) },
  {
    path: 'katalog',
    loadComponent: () => import('./features/catalog/catalog').then((m) => m.Catalog),
  },
  {
    path: 'katalog/:id',
    loadComponent: () => import('./features/game-details/game-details').then((m) => m.GameDetails),
  },
  {
    path: 'veranstaltungen',
    loadComponent: () => import('./features/lan-parties/lan-parties').then((m) => m.LanParties),
  },
  {
    path: 'veranstaltungen/:id',
    loadComponent: () =>
      import('./features/lan-party-details/lan-party-details').then((m) => m.LanPartyDetails),
  },
  { path: '**', redirectTo: '' },
];
