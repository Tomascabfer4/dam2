import { Component, OnInit } from '@angular/core';
import { ServiceTareaService } from '../ServiceTarea.service';
import { Tarea } from '../tarea';
import { TareaComponent } from "../tarea/tarea.component";
import { FormsModule } from '@angular/forms';
import { NgForOf } from '@angular/common';

@Component({
  selector: 'app-lista-tareas',
  standalone: true,
  imports: [TareaComponent, FormsModule, NgForOf],
  templateUrl: './lista-tareas.component.html',
  styleUrl: './lista-tareas.component.css'
})
export class ListaTareasComponent {
  //Creamos el array tareas de tipo Tarea
  tareas!: Tarea[];

  //Injectamos el servicio tareaServicio en la clase
  constructor(public tareaServicio: ServiceTareaService){
  }

  //Este metodo se ejecuta al crear el componente, dentro de el se
  //llama al metodo getTarea() para obtener los datos del array de tareas
  ngOnInit():void {
    this.tareas = this.tareaServicio.getTarea();
  }





}
