import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ModuloProfesional } from '../moduloProfesional';
import { FormsModule } from '@angular/forms';
import { LISTAMODULOS } from '../lista-modProf';

@Component({
  selector: 'app-datos',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './datos.component.html',
  styleUrl: './datos.component.css'
})

export class DatosComponent {
  
  modulosPrimero = ['PROG','BBDD','ED', 'LDM', 'FOL', 'SSII'];
  modulosSegundo = ['PMDM', 'Acceso a Datos', 'SGE', 'HLC'];
  asignatura: ModuloProfesional = {id: 1, nombre: 'SGE', horas: 4, docente: 'Marta', curso: '1º', url: 'assets/empresa.jpg'};
  curso!:String;
  botonprimero(): void
  {
    this.curso="primero";
  }
  botonsegundo(): void
  {
    this.curso="segundo";
  }
  mostrar=false;
  centro="I.E.S Inca Garcilaso";
  
  listamodulos = LISTAMODULOS;

  ponfondo = true;
}
