import { Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./seguridad/pages/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: '',
    loadComponent: () =>
      import('./layout/shell/shell.component').then(m => m.ShellComponent),
    canActivate: [AuthGuard],
    children: [
      { path: '',                redirectTo: 'equipo', pathMatch: 'full' },
      {
        path: 'equipo',
        loadComponent: () =>
          import('./operacion/pages/equipo/equipo.component').then(m => m.EquipoComponent)
      },
      {
        path: 'partido',
        loadComponent: () =>
          import('./operacion/pages/partido/partido.component').then(m => m.PartidoComponent)
      },
      {
        path: 'resultado',
        loadComponent: () =>
          import('./operacion/pages/resultado/resultado.component').then(m => m.ResultadoComponent)
      },
      {
        path: 'tabla-posiciones',
        loadComponent: () =>
          import('./operacion/pages/tabla-posiciones/tabla-posiciones.component').then(m => m.TablaPosicionesComponent)
      },
      {
        path: 'usuario',
        loadComponent: () =>
          import('./seguridad/pages/usuario/usuario.component').then(m => m.UsuarioComponent)
      },
    ]
  },
  { path: '**', redirectTo: 'login' }
];
