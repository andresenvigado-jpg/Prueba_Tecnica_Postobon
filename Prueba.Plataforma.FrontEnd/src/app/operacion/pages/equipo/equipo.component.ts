import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Equipo } from '../../../models/equipo.model';
import { EquipoService } from '../../../services/operacion/equipo.service';

@Component({
  selector: 'app-equipo',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './equipo.component.html',
  styleUrl: './equipo.component.scss'
})
export class EquipoComponent implements OnInit {

  equipos: Equipo[] = [];
  form: FormGroup;
  modoEdicion = false;
  mostrarFormulario = false;
  cargando = false;
  mensaje = '';
  error = '';

  constructor(
    private fb: FormBuilder,
    private equipoService: EquipoService
  ) {
    this.form = this.fb.group({
      id: [null],
      nombre: ['', Validators.required],
      ciudad: [''],
      escudoUrl: ['']
    });
  }

  ngOnInit(): void {
    this.cargarEquipos();
  }

  cargarEquipos(): void {
    this.cargando = true;
    this.equipoService.getAll().subscribe({
      next: (data) => { this.equipos = data; this.cargando = false; },
      error: () => { this.error = 'Error al cargar equipos'; this.cargando = false; }
    });
  }

  nuevo(): void {
    this.modoEdicion = false;
    this.mostrarFormulario = true;
    this.mensaje = '';
    this.error = '';
    this.form.reset();
  }

  editar(equipo: Equipo): void {
    this.modoEdicion = true;
    this.mostrarFormulario = true;
    this.mensaje = '';
    this.error = '';
    this.form.patchValue({
      id: equipo.id,
      nombre: equipo.nombre,
      ciudad: equipo.ciudad,
      escudoUrl: equipo.escudoUrl
    });
  }

  guardar(): void {
    if (this.form.invalid) return;

    this.cargando = true;
    this.mensaje = '';
    this.error = '';

    const datos: Equipo = this.form.getRawValue();

    const operacion = this.modoEdicion
      ? this.equipoService.update(datos)
      : this.equipoService.save(datos);

    operacion.subscribe({
      next: () => {
        this.mensaje = this.modoEdicion ? 'Equipo actualizado' : 'Equipo creado';
        this.mostrarFormulario = false;
        this.cargarEquipos();
      },
      error: (err) => {
        if (err.status === 409) {
          this.error = 'Ya existe un equipo activo con ese nombre';
        } else {
          const detalle = err?.error?.title || err?.error?.detail || err?.error
            || err?.message || `Error ${err?.status}`;
          this.error = typeof detalle === 'string' ? detalle : JSON.stringify(detalle);
        }
        console.error('Error al guardar equipo:', err);
        this.cargando = false;
      }
    });
  }

  inactivar(id: number): void {
    if (!confirm('¿Deseas inactivar este equipo?')) return;
    this.equipoService.inactivar(id).subscribe({
      next: () => { this.mensaje = 'Equipo inactivado'; this.cargarEquipos(); },
      error: () => { this.error = 'Error al inactivar'; }
    });
  }

  activar(id: number): void {
    this.equipoService.activar(id).subscribe({
      next: () => { this.mensaje = 'Equipo activado'; this.cargarEquipos(); },
      error: () => { this.error = 'Error al activar'; }
    });
  }

  cancelar(): void {
    this.mostrarFormulario = false;
    this.form.reset();
    this.mensaje = '';
    this.error = '';
  }

}
