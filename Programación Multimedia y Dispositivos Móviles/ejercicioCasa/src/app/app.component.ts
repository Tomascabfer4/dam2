import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DatosComponent } from "./datos/datos.component";
import { ListaComponent } from './lista/lista.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, DatosComponent, ListaComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'ejercicioCasa';
}
