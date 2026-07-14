import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Equipo } from '../../models/equipo.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EquipoService {

  private url = `${environment.apiUrl}/api/equipo`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Equipo[]> {
    return this.http.get<Equipo[]>(this.url);
  }

  getById(id: number): Observable<Equipo> {
    return this.http.get<Equipo>(`${this.url}/${id}`);
  }

  save(equipo: Equipo): Observable<any> {
    return this.http.post(this.url, equipo);
  }

  update(equipo: Equipo): Observable<any> {
    return this.http.put(this.url, equipo);
  }

  inactivar(id: number): Observable<any> {
    return this.http.patch(`${this.url}/${id}/inactivar`, {});
  }

  activar(id: number): Observable<any> {
    return this.http.patch(`${this.url}/${id}/activar`, {});
  }
}
