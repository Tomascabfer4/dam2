import { Routes } from '@angular/router';
import { FormularioComponent } from './Componentes/formulario/formulario.component';
import { ListaComponent } from './Componentes/lista/lista.component';

export const routes: Routes = [
    { path: 'RegistrarCliente', component: FormularioComponent },
    { path: 'ListadoClientes', component: ListaComponent }
];
