import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { DatosService } from '../datos.service';

@Component({
  selector: 'app-lista',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './lista.component.html',
  styleUrl: './lista.component.css'
})
export class ListaComponent {
  iod
}
