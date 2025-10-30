import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DatosService } from './datos.service';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  clientes: any[] =[];
  constructor(private servicioDatos: DatosService){}

  ngOnInit(): void{
    this.servicioDatos.getDatos().subscribe(
      (data) => {this.clientes = data.clientes}
    );
  }
}
