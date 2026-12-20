import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./features/home/home').then((m) => m.Home) },
  {
    path: 'katalog',
    loadComponent: () => import('./features/catalog/catalog').then((m) => m.Catalog),
  },
  {
    path: 'veranstaltungen',
    loadComponent: () => import('./features/lan-parties/lan-parties').then((m) => m.LanParties),
  },
  { path: '**', redirectTo: '' },
];
