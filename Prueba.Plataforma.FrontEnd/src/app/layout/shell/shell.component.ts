import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { Router } from '@angular/router';
import { AuthService } from '../../services/seguridad/auth.service';

interface NavItem {
  label: string;
  icon: string;
  ruta: string;
}

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent {

  menuAbierto = true;

  readonly navItems: NavItem[] = [
    { label: 'Equipos',           icon: '🛡️',  ruta: '/equipo' },
    { label: 'Partidos',          icon: '📅',  ruta: '/partido' },
    { label: 'Ingreso Resultados',icon: '⚽',  ruta: '/resultado' },
    { label: 'Tabla Posiciones',  icon: '🏆',  ruta: '/tabla-posiciones' },
    { label: 'Usuarios',          icon: '👤',  ruta: '/usuario' },
  ];

  constructor(private authService: AuthService, private router: Router) {}

  toggleMenu(): void {
    this.menuAbierto = !this.menuAbierto;
  }

  cerrarSesion(): void {
    this.authService.cerrarSesion();
    this.router.navigate(['/login']);
  }
}
