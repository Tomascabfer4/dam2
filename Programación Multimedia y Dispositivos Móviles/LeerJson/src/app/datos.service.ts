import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DatosService {

  private archivoDatos = 'datos.json'; //ruta del archivo json

  constructor(private http: HttpClient) { }

  getDatos(): Observable<any>{
   
    return this.http.get<any>(this.archivoDatos);
  }
}
