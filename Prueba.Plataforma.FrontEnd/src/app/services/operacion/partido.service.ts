import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Partido } from '../../models/partido.model';
import { environment } from '../../../environments/environment';

export interface PartidoFiltro {
  equipoId?: number;
  fechaDesde?: string;
  fechaHasta?: string;
  estado?: string;
}

@Injectable({
  providedIn: 'root'
})
export class PartidoService {

  private url = `${environment.apiUrl}/api/partido`;

  constructor(private http: HttpClient) {}

  getAll(filtro?: PartidoFiltro): Observable<Partido[]> {
    let params = new HttpParams();
    if (filtro?.equipoId)   params = params.set('equipoId',   filtro.equipoId);
    if (filtro?.fechaDesde) params = params.set('fechaDesde', filtro.fechaDesde);
    if (filtro?.fechaHasta) params = params.set('fechaHasta', filtro.fechaHasta);
    if (filtro?.estado)     params = params.set('estado',     filtro.estado);
    return this.http.get<Partido[]>(this.url, { params });
  }

  getById(id: number): Observable<Partido> {
    return this.http.get<Partido>(`${this.url}/${id}`);
  }

  save(partido: Partido): Observable<any> {
    return this.http.post(this.url, partido);
  }

  update(partido: Partido): Observable<any> {
    return this.http.put(this.url, partido);
  }

  registrarResultado(id: number, localScore: number, visitanteScore: number): Observable<any> {
    return this.http.patch(`${this.url}/${id}/resultado`, { localScore, visitanteScore });
  }

  inactivar(id: number): Observable<any> {
    return this.http.patch(`${this.url}/${id}/inactivar`, {});
  }

  activar(id: number): Observable<any> {
    return this.http.patch(`${this.url}/${id}/activar`, {});
  }
}
