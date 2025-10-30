import { Component } from '@angular/core';

@Component({
  selector: 'app-datos',
  standalone: true,
  imports: [],
  templateUrl: './datos.component.html',
  styleUrl: './datos.component.css'
})
export class DatosComponent {

  nombreEmpresa = "EmpresaMacacos";
  cif = "209503983803H";
  email = "EmpresaMacacos@gmail.com";
  direccion = "Calle de la Esperanza, 27, 28012 Madrid, España";

}
