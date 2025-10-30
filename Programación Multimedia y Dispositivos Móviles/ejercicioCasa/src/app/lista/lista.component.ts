import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Finca } from '../finca';
import { LISTAFINCAS } from '../lista-fincas';

@Component({
  selector: 'app-lista',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './lista.component.html',
  styleUrl: './lista.component.css'
})
export class ListaComponent {
    listafincas = LISTAFINCAS;


    localidades = ['Cordoba' , 'Montilla', 'La Rambla'];
}
