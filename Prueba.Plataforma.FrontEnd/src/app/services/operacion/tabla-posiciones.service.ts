import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TablaPosiciones } from '../../models/tabla-posiciones.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TablaPosicionesService {

  private url = `${environment.apiUrl}/api/tablaposiciones`;

  constructor(private http: HttpClient) {}

  calcular(): Observable<TablaPosiciones[]> {
    return this.http.get<TablaPosiciones[]>(this.url);
  }
}
