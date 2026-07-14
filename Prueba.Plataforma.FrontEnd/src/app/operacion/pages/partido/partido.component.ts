import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Partido, ESTADOS_PARTIDO } from '../../../models/partido.model';
import { Equipo } from '../../../models/equipo.model';
import { PartidoService } from '../../../services/operacion/partido.service';
import { EquipoService } from '../../../services/operacion/equipo.service';

@Component({
  selector: 'app-partido',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './partido.component.html',
  styleUrl: './partido.component.scss'
})
export class PartidoComponent implements OnInit {

  partidos: Partido[] = [];
  equipos: Equipo[] = [];
  form: FormGroup;
  filtroForm: FormGroup;
  modoEdicion = false;
  mostrarFormulario = false;
  cargando = false;
  mensaje = '';
  error = '';

  readonly estados = ESTADOS_PARTIDO;

  constructor(
    private fb: FormBuilder,
    private partidoService: PartidoService,
    private equipoService: EquipoService
  ) {
    this.form = this.fb.group({
      id: [null],
      fecha: ['', Validators.required],
      localTeamId: [null, Validators.required],
      visitanteTeamId: [null, Validators.required],
      localScore: [null],
      visitanteScore: [null],
      estado: ['programado', Validators.required]
    }, { validators: this.validarEquiposDiferentes });

    this.filtroForm = this.fb.group({
      equipoId: [null],
      fechaDesde: [''],
      fechaHasta: [''],
      estado: ['']
    });
  }

  ngOnInit(): void {
    this.equipoService.getAll().subscribe({
      next: (data) => { this.equipos = data; },
      error: () => { this.error = 'Error al cargar equipos'; }
    });
    this.cargarPartidos();
  }

  private validarEquiposDiferentes(group: FormGroup) {
    const local = group.get('localTeamId')?.value;
    const visitante = group.get('visitanteTeamId')?.value;
    if (local && visitante && local == visitante) {
      return { mismoEquipo: true };
    }
    return null;
  }

  cargarPartidos(): void {
    this.cargando = true;
    const f = this.filtroForm.value;
    this.partidoService.getAll({
      equipoId:   f.equipoId   || undefined,
      fechaDesde: f.fechaDesde || undefined,
      fechaHasta: f.fechaHasta || undefined,
      estado:     f.estado     || undefined
    }).subscribe({
      next: (data) => { this.partidos = data; this.cargando = false; },
      error: () => { this.error = 'Error al cargar partidos'; this.cargando = false; }
    });
  }

  limpiarFiltros(): void {
    this.filtroForm.reset();
    this.cargarPartidos();
  }

  nuevo(): void {
    this.modoEdicion = false;
    this.mostrarFormulario = true;
    this.mensaje = '';
    this.error = '';
    this.form.reset({ estado: 'programado' });
  }

  editar(partido: Partido): void {
    this.modoEdicion = true;
    this.mostrarFormulario = true;
    this.mensaje = '';
    this.error = '';
    this.form.patchValue({
      id: partido.id,
      fecha: this.toDatetimeLocal(partido.fecha),
      localTeamId: partido.localTeamId,
      visitanteTeamId: partido.visitanteTeamId,
      localScore: partido.localScore,
      visitanteScore: partido.visitanteScore,
      estado: partido.estado
    });
  }

  guardar(): void {
    if (this.form.invalid) return;

    this.cargando = true;
    this.mensaje = '';
    this.error = '';

    const datos: Partido = this.form.getRawValue();

    const operacion = this.modoEdicion
      ? this.partidoService.update(datos)
      : this.partidoService.save(datos);

    operacion.subscribe({
      next: () => {
        this.mensaje = this.modoEdicion ? 'Partido actualizado' : 'Partido creado';
        this.mostrarFormulario = false;
        this.cargarPartidos();
      },
      error: (err) => {
        const detalle = err?.error?.title || err?.error?.detail || err?.error
          || err?.message || `Error ${err?.status}`;
        this.error = typeof detalle === 'string' ? detalle : JSON.stringify(detalle);
        this.cargando = false;
      }
    });
  }

  inactivar(id: number): void {
    if (!confirm('¿Deseas inactivar este partido?')) return;
    this.partidoService.inactivar(id).subscribe({
      next: () => { this.mensaje = 'Partido inactivado'; this.cargarPartidos(); },
      error: () => { this.error = 'Error al inactivar'; }
    });
  }

  activar(id: number): void {
    this.partidoService.activar(id).subscribe({
      next: () => { this.mensaje = 'Partido activado'; this.cargarPartidos(); },
      error: () => { this.error = 'Error al activar'; }
    });
  }

  cancelar(): void {
    this.mostrarFormulario = false;
    this.form.reset({ estado: 'programado' });
    this.mensaje = '';
    this.error = '';
  }


  nombreEquipo(id: number): string {
    return this.equipos.find(e => e.id === +id)?.nombre ?? '—';
  }

  estadoLabel(estado: string): string {
    const map: Record<string, string> = {
      programado: 'Programado',
      jugado:     'Jugado',
      suspendido: 'Suspendido',
      cancelado:  'Cancelado'
    };
    return map[estado] ?? estado;
  }

  estadoClase(estado: string): string {
    const map: Record<string, string> = {
      programado: 'badge-info',
      jugado:     'badge-active',
      suspendido: 'badge-warning',
      cancelado:  'badge-inactive'
    };
    return map[estado] ?? '';
  }

  private toDatetimeLocal(fecha: string): string {
    if (!fecha) return '';
    const d = new Date(fecha);
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth()+1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
  }
}
