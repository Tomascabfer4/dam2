import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NavegacionComponent } from "./navegacion/navegacion.component";
import { FormularioComponent } from "./formulario/formulario.component";
import { ListaTareasComponent } from "./lista-tareas/lista-tareas.component";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavegacionComponent, FormularioComponent, ListaTareasComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'AppTareas';
}
