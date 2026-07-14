import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Usuario } from '../../../models/usuario.model';
import { UsuarioService } from '../../../services/seguridad/usuario.service';

@Component({
  selector: 'app-usuario',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './usuario.component.html',
  styleUrl: './usuario.component.scss'
})
export class UsuarioComponent implements OnInit {

  usuarios: Usuario[] = [];
  form: FormGroup;
  modoEdicion: boolean = false;
  mostrarFormulario: boolean = false;
  cargando: boolean = false;
  mensaje: string = '';
  error: string = '';

  constructor(
    private fb: FormBuilder,
    private usuarioService: UsuarioService
  ) {
    this.form = this.fb.group({
      usuarioLogin: ['', Validators.required],
      pass: [''],
      documento: ['', Validators.required],
      correo: ['', [Validators.required, Validators.email]]
    });
  }

  ngOnInit(): void {
    this.cargarUsuarios();
  }

  cargarUsuarios(): void {
    this.cargando = true;
    this.usuarioService.getAll().subscribe({
      next: (data: Usuario[]) => {
        this.usuarios = data;
        this.cargando = false;
      },
      error: () => {
        this.error = 'Error al cargar usuarios';
        this.cargando = false;
      }
    });
  }

  nuevo(): void {
    this.modoEdicion = false;
    this.mostrarFormulario = true;
    this.form.reset();
    this.form.get('pass')?.setValidators(Validators.required);
    this.form.get('usuarioLogin')?.enable();
    this.form.get('pass')?.updateValueAndValidity();
  }

  editar(usuario: Usuario): void {
    this.modoEdicion = true;
    this.mostrarFormulario = true;
    this.form.patchValue({
      usuarioLogin: usuario.usuarioLogin,
      documento: usuario.documento,
      correo: usuario.correo
    });
    this.form.get('pass')?.clearValidators();
    this.form.get('pass')?.updateValueAndValidity();
    this.form.get('usuarioLogin')?.disable();
  }

  guardar(): void {
    if (this.form.invalid) return;

    this.cargando = true;
    this.mensaje = '';
    this.error = '';

    const datos: Usuario = { ...this.form.getRawValue() };

    const operacion = this.modoEdicion
      ? this.usuarioService.update(datos)
      : this.usuarioService.save(datos);

    operacion.subscribe({
      next: () => {
        this.mensaje = this.modoEdicion ? 'Usuario actualizado' : 'Usuario creado';
        this.mostrarFormulario = false;
        this.cargarUsuarios();
      },
      error: () => {
        this.error = this.modoEdicion ? 'Error al actualizar' : 'El usuario ya existe';
        this.cargando = false;
      }
    });
  }

  inactivar(usuarioLogin: string): void {
    if (!confirm('¿Deseas inactivar este usuario?')) return;
    this.usuarioService.inactivar(usuarioLogin).subscribe({
      next: () => { this.mensaje = 'Usuario inactivado'; this.cargarUsuarios(); },
      error: () => this.error = 'Error al inactivar'
    });
  }

  activar(usuarioLogin: string): void {
    this.usuarioService.activar(usuarioLogin).subscribe({
      next: () => { this.mensaje = 'Usuario activado'; this.cargarUsuarios(); },
      error: () => this.error = 'Error al activar'
    });
  }

  cancelar(): void {
    this.mostrarFormulario = false;
    this.form.reset();
    this.mensaje = '';
    this.error = '';
  }

}