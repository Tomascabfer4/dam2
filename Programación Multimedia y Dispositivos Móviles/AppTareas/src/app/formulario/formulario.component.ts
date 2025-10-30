import { Component } from '@angular/core';
import { ServiceTareaService } from '../ServiceTarea.service';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-formulario',
  standalone: true,
  imports: [],
  templateUrl: './formulario.component.html',
  styleUrl: './formulario.component.css'
})
export class FormularioComponent {

  rutaServidor = 'http://localhost/appTareas/almacenar.php';

  //Para inyectar ServiceTareaService en la clase
  constructor(public tareaServicio: ServiceTareaService, private http: HttpClient){
  }

  //Con este metodo añadimos una tarea al array del servicio ServiceTarea,
  //cogemos como valor los datos que introduce el usuario desde el html
  //y limpiamos titulo y descripcion para que la proxima entrada este limpia.
  addTarea(titulo: HTMLInputElement, descripcion: HTMLTextAreaElement, prioridad: HTMLInputElement){
    this.tareaServicio.addTarea({titulo: titulo.value, descripcion: descripcion.value, hide: true, modificar: false, prioridad: prioridad.checked});
    titulo.value = '';
    descripcion.value = '';
    prioridad.checked = false;
    //Para que despues de escribir una tarea se posicione automaticamente para poder escribir un nuevo titulo
    titulo.focus();
    return false; //Para que no se reinicie la pagina al enviar el formulario
  }

  onSubmit(formulario: any) {
    if (formulario.valid) {
      this.http.post(this.rutaServidor, this.tareaServicio).subscribe(
        (response) =>{console.log('Respuesta del servidor; ', response)}
      );
      formulario.reset(); // Resetea el formulario después de enviarlo
    }
  }

}
