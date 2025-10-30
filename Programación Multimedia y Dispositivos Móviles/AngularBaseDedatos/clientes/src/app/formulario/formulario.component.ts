import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Cliente } from '../cliente';
import { DatosService } from '../datos.service';

@Component({
  selector: 'app-formulario',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './formulario.component.html',
  styleUrl: './formulario.component.css'
})
export class FormularioComponent {
  
  usuario : Cliente = {
    nombre: '',
    apellidos: '',
    telefono: 0,
    email:''
  };
  
  constructor(private datosService: DatosService){
  }

  onSubmit(formulario: any) {
    if (formulario.valid) {      
      this.datosService.almacenarUsuarios(this.usuario).subscribe(
        (response)=>{console.log('Respuesta del servidor; ', response)}
      );
      formulario.reset(); // Resetea el formulario después de enviarlo
   }
   return false;
  }
}

