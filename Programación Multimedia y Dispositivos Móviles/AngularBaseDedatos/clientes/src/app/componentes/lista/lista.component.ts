import { Component, OnInit } from '@angular/core';
import { DatosService } from '../../datos.service';
import { CommonModule } from '@angular/common';
import { Cliente } from '../../cliente';
import { ClienteComponent } from '../cliente/cliente.component';

@Component({
  selector: 'app-lista',
  standalone: true,
  imports: [CommonModule,ClienteComponent],
  templateUrl: './lista.component.html',
  styleUrl: './lista.component.css'
})
export class ListaComponent implements OnInit {
  usuarios: Cliente[] = [];
  constructor(private datosService: DatosService) {}

  ngOnInit(): void {
    // Llamar al servicio para obtener los datos del backend
    this.datosService.getUsuarios().subscribe({
      next: (data) => {
        this.usuarios = data; // Asignar los datos al array obtenidos del backend
        console.log('Datos obtenidos:', this.usuarios);
      },
      error: (err) => {
        console.error('Error al obtener los datos:', err);
      }
    });
  }
}
