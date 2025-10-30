import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Cliente } from './cliente';

@Injectable({
  providedIn: 'root'
})
export class DatosService {

  private servidor = 'http://localhost/datos/Leer1.php'; // URL del backend PHP
  private rutaSevidor = 'http://localhost/datos/Almacenar1.php';
  private rutaSevidorBorrar = 'http://localhost/datos/Borrar.php';

  constructor(private http: HttpClient) { }

  // Método para obtener los datos
  getUsuarios(): Observable<any> {
    return this.http.get<any>(this.servidor);
  }

  almacenarUsuarios(user: Cliente): Observable<any> {
    return this.http.post<any>(this.rutaSevidor, user);

  }

  // Función para eliminar un usuario por su ID
  borrarUsuario(datoCliente: Cliente): Observable<any> {

    return this.http.post<any>(this.rutaSevidorBorrar, datoCliente);
  }


}
