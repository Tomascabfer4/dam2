import { Component, Input } from '@angular/core';
import { Tarea } from '../tarea';
import { ServiceTareaService } from '../ServiceTarea.service';
import { NgIf } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DatosService } from '../datos.service';

@Component({
  selector: 'app-tarea',
  standalone: true,
  imports: [NgIf, CommonModule, FormsModule],
  templateUrl: './tarea.component.html',
  styleUrl: './tarea.component.css'
})
export class TareaComponent {
  @Input() tarearec!: Tarea;

  constructor(public tareaServicio: ServiceTareaService, private datosService: DatosService){}
  
  editarTarea(tarea: Tarea) {
    tarea.modificar = !tarea.modificar;
  }
  
  guardarDescripcion(tarea: Tarea, nuevaDescripcion: string) {
    tarea.descripcion = nuevaDescripcion;
    tarea.modificar = false;
  }

  deleteTarea(tarea: Tarea){
    this.tareaServicio.deleteTarea(tarea);
  }


  ngOnInit():void {
    // Llamar al servicio para obtener los datos del backend
    this.datosService.getTareas().subscribe({
      next: (data) => {
        this.tarearec = data; // Asignar los datos del array
        console.log("Datos obtenidos:", this.tarearec);
      },
      error: (err) => {
        console.error("Error al obtener los datos:", err);
      }
    });
  }
}
