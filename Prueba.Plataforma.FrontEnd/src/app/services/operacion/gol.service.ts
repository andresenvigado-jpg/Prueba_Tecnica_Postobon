import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Gol } from '../../models/gol.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class GolService {

  private url = `${environment.apiUrl}/api/gol`;

  constructor(private http: HttpClient) {}

  getByPartido(partidoId: number): Observable<Gol[]> {
    return this.http.get<Gol[]>(`${this.url}/partido/${partidoId}`);
  }

  save(gol: Gol): Observable<any> {
    return this.http.post(this.url, gol);
  }

  update(gol: Gol): Observable<any> {
    return this.http.put(this.url, gol);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.url}/${id}`);
  }
}
