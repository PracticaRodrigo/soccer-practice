import { Routes } from '@angular/router';
import { Leagues } from './components/leagues/leagues';
import { Teams } from './components/teams/teams';

export const routes: Routes = [
  { path: '', redirectTo: 'leagues', pathMatch: 'full' },
  { path: 'leagues', component: Leagues },
  { path: 'teams', component: Teams },
  { path: '**', redirectTo: 'leagues' }
];