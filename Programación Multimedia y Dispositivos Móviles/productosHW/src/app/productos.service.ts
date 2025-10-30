import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ProductosService {
  productos!: Producto[];

  constructor() {
    this.productos = {
      { nombre: 'Tortilla', precio: 3 },
      { nombre: 'Chorizo', precio: 4 },
      { nombre: 'Salchichas', precio: 2 },
      { nombre: 'Pan', precio: 1 },
      { nombre: 'Gusanitos', precio: 1 },
      { nombre: 'Coca-Cola', precio: 1 },
      { nombre: 'Cerveza', precio: 1 },
      { nombre: 'Agua', precio: 1 },
      { nombre: 'Yogur', precio: 2 },
      { nombre: 'Leche', precio: 3 },
    }
   }
}
