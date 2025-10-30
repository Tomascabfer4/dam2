import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DatosService {
  private servidor = 'http://localhost/appTareas/leer.php';

  constructor(private http: HttpClient) { }

  getTareas(): Observable<any> {
    return this.http.get<any>(this.servidor);
  }
}
