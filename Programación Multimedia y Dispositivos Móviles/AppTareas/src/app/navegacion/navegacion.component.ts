import { Component, input} from '@angular/core';
import { Tarea } from '../tarea';
import { ServiceTareaService } from '../ServiceTarea.service';

import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-navegacion',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './navegacion.component.html',
  styleUrl: './navegacion.component.css'
})
export class NavegacionComponent {
  tareas!: Tarea[];
  numTareas!: number;

  //Injectamos el servicio tareaServicio en la clase
  constructor(public tareaServicio: ServiceTareaService){
  }
  
}
