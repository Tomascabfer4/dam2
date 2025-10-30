import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CocheComponent } from "./componentes/coche/coche.component";
import { MarcaComponent } from "./componentes/marca/marca.component";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CocheComponent, MarcaComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'filtrarCoches';
}
