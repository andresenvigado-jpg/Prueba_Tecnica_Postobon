import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Partido, ESTADOS_PARTIDO } from '../../../models/partido.model';
import { Equipo } from '../../../models/equipo.model';
import { Gol } from '../../../models/gol.model';
import { PartidoService } from '../../../services/operacion/partido.service';
import { EquipoService } from '../../../services/operacion/equipo.service';
import { GolService } from '../../../services/operacion/gol.service';

@Component({
  selector: 'app-resultado',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './resultado.component.html',
  styleUrl: './resultado.component.scss'
})
export class ResultadoComponent implements OnInit {

  partidos: Partido[] = [];
  equipos: Equipo[] = [];
  goles: Gol[] = [];

  partidoSeleccionado: Partido | null = null;
  equiposDelPartido: Equipo[] = [];

  filtroEstado = '';
  readonly estados = ESTADOS_PARTIDO;

  formResultado: FormGroup;
  formGol: FormGroup;

  cargando = false;
  cargandoGoles = false;
  mensaje = '';
  error = '';

  constructor(
    private fb: FormBuilder,
    private partidoService: PartidoService,
    private equipoService: EquipoService,
    private golService: GolService
  ) {
    this.formResultado = this.fb.group({
      localScore:     [null, [Validators.required, Validators.min(0)]],
      visitanteScore: [null, [Validators.required, Validators.min(0)]]
    });

    this.formGol = this.fb.group({
      equipoId:    [null, Validators.required],
      minuto:      [null, [Validators.min(1), Validators.max(120)]],
      descripcion: ['']
    });
  }

  ngOnInit(): void {
    this.equipoService.getAll().subscribe({
      next: (data) => { this.equipos = data; },
      error: () => { this.error = 'Error al cargar equipos'; }
    });
    this.cargarPartidos();
  }

  cargarPartidos(): void {
    this.cargando = true;
    this.partidoService.getAll(this.filtroEstado ? { estado: this.filtroEstado } : undefined).subscribe({
      next: (data) => { this.partidos = data; this.cargando = false; },
      error: () => { this.error = 'Error al cargar partidos'; this.cargando = false; }
    });
  }

  seleccionarPartido(partido: Partido): void {
    this.partidoSeleccionado = partido;
    this.mensaje = '';
    this.error = '';
    this.formResultado.reset({
      localScore:     partido.localScore ?? null,
      visitanteScore: partido.visitanteScore ?? null
    });
    this.formGol.reset();
    this.equiposDelPartido = this.equipos.filter(
      e => e.id === partido.localTeamId || e.id === partido.visitanteTeamId
    );
    this.cargarGoles();
  }

  cargarGoles(): void {
    if (!this.partidoSeleccionado?.id) return;
    this.cargandoGoles = true;
    this.golService.getByPartido(this.partidoSeleccionado.id).subscribe({
      next: (data) => { this.goles = data; this.cargandoGoles = false; },
      error: () => { this.cargandoGoles = false; }
    });
  }

  guardarResultado(): void {
    if (this.formResultado.invalid || !this.partidoSeleccionado?.id) return;

    this.cargando = true;
    this.mensaje = '';
    this.error = '';

    const { localScore, visitanteScore } = this.formResultado.value;

    this.partidoService.registrarResultado(this.partidoSeleccionado.id, localScore, visitanteScore).subscribe({
      next: () => {
        this.mensaje = 'Resultado registrado. Partido marcado como Jugado.';
        this.cargarPartidos();
        // Actualiza el partido seleccionado localmente
        this.partidoSeleccionado = {
          ...this.partidoSeleccionado!,
          localScore,
          visitanteScore,
          estado: 'jugado'
        };
        this.cargando = false;
      },
      error: (err) => {
        const d = err?.error?.title || err?.error?.detail || err?.error || err?.message || `Error ${err?.status}`;
        this.error = typeof d === 'string' ? d : JSON.stringify(d);
        this.cargando = false;
      }
    });
  }

  agregarGol(): void {
    if (this.formGol.invalid || !this.partidoSeleccionado?.id) return;

    this.cargandoGoles = true;
    this.mensaje = '';
    this.error = '';

    const gol: Gol = {
      ...this.formGol.value,
      partidoId: this.partidoSeleccionado.id
    };

    this.golService.save(gol).subscribe({
      next: () => {
        this.mensaje = 'Gol registrado';
        this.formGol.reset();
        this.cargarGoles();
      },
      error: (err) => {
        const d = err?.error?.title || err?.error?.detail || err?.error || err?.message || `Error ${err?.status}`;
        this.error = typeof d === 'string' ? d : JSON.stringify(d);
        this.cargandoGoles = false;
      }
    });
  }

  eliminarGol(id: number): void {
    if (!confirm('¿Eliminar este gol?')) return;
    this.golService.delete(id).subscribe({
      next: () => { this.mensaje = 'Gol eliminado'; this.cargarGoles(); },
      error: () => { this.error = 'Error al eliminar gol'; }
    });
  }

  deseleccionar(): void {
    this.partidoSeleccionado = null;
    this.goles = [];
    this.mensaje = '';
    this.error = '';
  }

  estadoLabel(estado: string): string {
    const map: Record<string, string> = {
      programado: 'Programado', jugado: 'Jugado',
      suspendido: 'Suspendido', cancelado: 'Cancelado'
    };
    return map[estado] ?? estado;
  }

  estadoClase(estado: string): string {
    const map: Record<string, string> = {
      programado: 'badge-info',   jugado:    'badge-active',
      suspendido: 'badge-warning', cancelado: 'badge-inactive'
    };
    return map[estado] ?? '';
  }

  puedeRegistrarResultado(): boolean {
    return !!this.partidoSeleccionado &&
      this.partidoSeleccionado.estado !== 'cancelado' &&
      this.partidoSeleccionado.estado !== 'suspendido';
  }

  puedeAgregarGoles(): boolean {
    return !!this.partidoSeleccionado &&
      this.partidoSeleccionado.estado !== 'cancelado';
  }

  nombreEquipo(id: number): string {
    return this.equipos.find(e => e.id === +id)?.nombre ?? '—';
  }

}
