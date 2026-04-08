import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'maintenance', pathMatch: 'full' },
  {
    path: 'maintenance',
    children: [
      { path: '', redirectTo: 'hardware', pathMatch: 'full' },
      {
        path: 'hardware',
        loadComponent: () => import('./components/hardware-list/hardware-list.component').then(m => m.HardwareListComponent)
      },
      {
        path: 'hardware/new',
        loadComponent: () => import('./components/hardware-form/hardware-form.component').then(m => m.HardwareFormComponent)
      },
      {
        path: 'hardware/:id',
        loadComponent: () => import('./components/hardware-form/hardware-form.component').then(m => m.HardwareFormComponent)
      },
      {
        path: 'software',
        loadComponent: () => import('./components/software-list/software-list.component').then(m => m.SoftwareListComponent)
      },
      {
        path: 'software/new',
        loadComponent: () => import('./components/software-form/software-form.component').then(m => m.SoftwareFormComponent)
      },
      {
        path: 'software/:id',
        loadComponent: () => import('./components/software-form/software-form.component').then(m => m.SoftwareFormComponent)
      }
    ]
  }
];
