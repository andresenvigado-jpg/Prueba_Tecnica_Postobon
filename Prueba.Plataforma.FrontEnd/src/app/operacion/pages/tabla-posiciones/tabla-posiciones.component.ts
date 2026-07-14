import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TablaPosiciones } from '../../../models/tabla-posiciones.model';
import { TablaPosicionesService } from '../../../services/operacion/tabla-posiciones.service';

@Component({
  selector: 'app-tabla-posiciones',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tabla-posiciones.component.html',
  styleUrl: './tabla-posiciones.component.scss'
})
export class TablaPosicionesComponent implements OnInit {

  tabla: TablaPosiciones[] = [];
  cargando = false;
  error = '';
  ultimaActualizacion: Date | null = null;

  constructor(private tablaPosicionesService: TablaPosicionesService) {}

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando = true;
    this.error = '';
    this.tablaPosicionesService.calcular().subscribe({
      next: (data) => {
        this.tabla = data;
        this.ultimaActualizacion = new Date();
        this.cargando = false;
      },
      error: () => {
        this.error = 'Error al cargar la tabla de posiciones';
        this.cargando = false;
      }
    });
  }

  posClase(pos: number): string {
    if (pos === 1) return 'pos-oro';
    if (pos === 2) return 'pos-plata';
    if (pos === 3) return 'pos-bronce';
    return '';
  }

  dgFormato(dg: number): string {
    return dg > 0 ? `+${dg}` : `${dg}`;
  }

}
