import { Component, Input } from '@angular/core';
import { Cliente } from '../../cliente';
import { CommonModule } from '@angular/common';
import { ClienteService } from '../../cliente.service';

@Component({
  selector: 'app-cliente',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cliente.component.html',
  styleUrl: './cliente.component.css'
})
export class ClienteComponent {
  @Input() cliente!: Cliente;
}
