import { Injectable } from '@angular/core';
import { Cliente } from './cliente';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class ClienteService {
  private servidor = 'http://localhost/GestionClientes/leer.php';

  constructor(private http: HttpClient) {}

  getClientes(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>(this.servidor);
  }

  addCliente(cliente: Cliente): Observable<any> {
    return this.http.post(this.servidor, cliente);
  }

}
