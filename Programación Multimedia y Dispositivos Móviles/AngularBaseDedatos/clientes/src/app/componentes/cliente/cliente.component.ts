import { Component, input, Input } from '@angular/core';
import { Cliente } from '../../cliente';
import { DatosService } from '../../datos.service';

@Component({
  selector: 'app-cliente',
  standalone: true,
  imports: [],
  templateUrl: './cliente.component.html',
  styleUrl: './cliente.component.css'
})
export class ClienteComponent {
  @Input() clienteActual!: Cliente;
  clienteBorrar!: Cliente;

  constructor(private datosService: DatosService){}

  

  deleteCliente(datoBorrar: Cliente){
    this.clienteBorrar = datoBorrar;
    this.datosService.borrarUsuario(this.clienteBorrar).subscribe((response: any) => {
      if (response.status) {
        alert('Usuario eliminado con éxito');
        //this.loadUsers(); // Recargar la lista después de eliminar
      } else {
        alert('Error al eliminar el usuario');
      }
    });
    window.location.reload();

  }

 

}
