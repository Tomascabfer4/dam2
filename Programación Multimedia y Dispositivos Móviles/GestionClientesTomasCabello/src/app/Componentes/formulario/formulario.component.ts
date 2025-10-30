import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-formulario',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './formulario.component.html',
  styleUrl: './formulario.component.css'
})
export class FormularioComponent {
  rutaServidor = 'http://localhost/GestionClientes/almacenar.php';
  cliente = {
    nombre: '',
    apellidos: '',
    telefono: '',
    email: '',
  };

  constructor(private http: HttpClient){
  }

  onSubmit(formulario: any) {
    if (formulario.valid) {
      this.http.post(this.rutaServidor, this.cliente).subscribe(
        (response) =>{console.log('Respuesta del servidor; ', response)}
      );
      formulario.reset(); // Resetea el formulario después de enviarlo
    }
  }
}
