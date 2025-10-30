import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DatosService } from '../datos.service';

@Component({
  selector: 'app-inicio',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './inicio.component.html',
  styleUrl: './inicio.component.css'
})
export class InicioComponent {
  equipos: any[] = [];
  constructor(private datosService: DatosService) {}

  
  ngOnInit(): void{
    // Llamar al servicio para obtener los datos del backend
    this.datosService.getEquipos().subscribe({
      next: (data) => {
        this.equipos = data; // Asignar los datos del array
        console.log("Datos obtenidos:", this.equipos);
      },
      error: (err) => {
        console.error("Error al obtener los datos:", err);
      }
    });
  }
}
