import { Component } from '@angular/core';
import { ClienteService } from '../../cliente.service';
import { Cliente } from '../../cliente';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClienteComponent } from "../cliente/cliente.component";

@Component({
  selector: 'app-lista',
  standalone: true,
  imports: [CommonModule, FormsModule, ClienteComponent],
  templateUrl: './lista.component.html',
  styleUrl: './lista.component.css'
})
export class ListaComponent {
  clientes: Cliente[] = [];

  constructor(private clienteService: ClienteService) {
  }

  ngOnInit(): void{
    // Llamar al servicio para obtener los datos del backend
    this.clienteService.getClientes().subscribe({
      next: (data) => {
        this.clientes = data; // Asignar los datos del array
        console.log("Datos obtenidos:", this.clientes);
      },
      error: (err) => {
        console.error("Error al obtener los datos:", err);
      }
    });
  }
}
