import { Routes } from '@angular/router';

import { HomePage } from './features/home/pages/home-page';
import { AppShellComponent } from './shared/layouts/app-shell/app-shell.component';

export const routes: Routes = [
  {
    path: '',
    component: AppShellComponent,
    children: [
      {
        path: '',
        pathMatch: 'full',
        component: HomePage
      }
    ]
  },
  {
    path: '**',
    redirectTo: ''
  }
];
