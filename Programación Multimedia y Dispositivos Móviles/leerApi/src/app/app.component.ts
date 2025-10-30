import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ApiService } from './api.service';
import { CommonModule} from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  contenido: any;
  constructor(private servicioApi: ApiService){}

  ngOnInit(): void{
    this.servicioApi.getDatos().subscribe((data) => {this.contenido = data;})
  }

  botonGet() { 
    this.servicioApi.getDatos().subscribe((data) => {this.contenido = data;})
  }

  botonPost() { 
    this.servicioApi.PostDatos().subscribe((data) => {this.contenido = data;})
  }
}  
