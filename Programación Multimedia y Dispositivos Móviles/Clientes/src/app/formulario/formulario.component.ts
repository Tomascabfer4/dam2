import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-formulario',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './formulario.component.html',
  styleUrl: './formulario.component.css'
})
export class FormularioComponent {
  rutaServidor = 'http://localhost/datos/almacenar.php';
  usuario = {
    nombre: '',
    apellidos: ''
  };

  constructor(private http: HttpClient){
  }

  onSubmit(formulario: any) {
    if (formulario.valid) {
      this.http.post(this.rutaServidor, this.usuario).subscribe(
        (response) =>{console.log('Respuesta del servidor; ', response)}
      );
      formulario.reset(); // Resetea el formulario después de enviarlo
    }
  }

}
