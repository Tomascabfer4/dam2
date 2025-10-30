import { Component } from '@angular/core';
import { LeerJsonService } from '../../servicios/leer-json.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-coche',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './coche.component.html',
  styleUrl: './coche.component.css'
})
export class CocheComponent {
  marcascoches: any[] =[];
  seleccionado: any;
  constructor(private servicioJson: LeerJsonService){}

  ngOnInit(): void{
    this.servicioJson.getDatos().subscribe(
      (data) => { this.marcascoches = data.coches}
    );
  }
}
