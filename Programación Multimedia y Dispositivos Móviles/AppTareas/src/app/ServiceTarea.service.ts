import { Injectable } from '@angular/core';
import { Tarea } from './tarea';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ServiceTareaService {
//Definimos array tareas del tipo Tarea.
  tareas!: Tarea[];
  
  //En el constructor añadimos dos tareas al array
  constructor() { 
    this.tareas = [];
      this.tareas = [
        {titulo: 'Estudiar', descripcion: 'Examen de programación en Java', hide: true, modificar: false, prioridad: false},
        {titulo: 'Inglés', descripcion: 'Clase de Inglés a las 17:00 horas', hide: true, modificar: false, prioridad: false}
      ]
  }

  //Devuelve el numero de tareas
  getNumTareas(){
    return this.tareas.length;
  }

  //Simplemente devuelve el valor del array tareas
  getTarea(){
    return this.tareas;
  }

  //Definimos el parametro tarea de tipo Tarea para poder incluir mas tareas en el array
  addTarea(tarea: Tarea){
    this.tareas.push(tarea)
  }

  //Metodo para eliminar una tarea de tareas, el metodo indexof busca la tarea en el array
  //y devuelve -1 si no la encuentra, despues preguntamos si index es diferente a -1
  //si se cumple se elimina la tarea
  deleteTarea(tarea:Tarea){
    const index = this.tareas.indexOf(tarea);
    if (index != -1) {
      this.tareas.splice(index, 1);
    }
  }
}
