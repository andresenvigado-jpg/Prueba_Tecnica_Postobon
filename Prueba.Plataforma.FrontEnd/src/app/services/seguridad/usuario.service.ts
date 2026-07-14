import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Usuario } from '../../models/usuario.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {

  private url = `${environment.apiUrl}/api/usuario`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Usuario[]> {
    return this.http.get<Usuario[]>(this.url);
  }

  getByLogin(usuarioLogin: string): Observable<Usuario> {
    return this.http.get<Usuario>(`${this.url}/${usuarioLogin}`);
  }

  save(usuario: Usuario): Observable<any> {
    return this.http.post(this.url, usuario);
  }

  update(usuario: Usuario): Observable<any> {
    return this.http.put(this.url, usuario);
  }

  cambiarPass(usuarioLogin: string, nuevaPass: string): Observable<any> {
    return this.http.patch(`${this.url}/${usuarioLogin}/pass`, JSON.stringify(nuevaPass), {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  inactivar(usuarioLogin: string): Observable<any> {
    return this.http.patch(`${this.url}/${usuarioLogin}/inactivar`, {});
  }

  activar(usuarioLogin: string): Observable<any> {
    return this.http.patch(`${this.url}/${usuarioLogin}/activar`, {});
  }
}