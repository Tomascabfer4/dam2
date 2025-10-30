import { Routes } from '@angular/router';
import { FormularioComponent } from './formulario/formulario.component';
import { ListaComponent } from './componentes/lista/lista.component';

export const routes: Routes = [    
    {path: 'Registrar', component: FormularioComponent},
    {path: 'Clientes', component: ListaComponent}
];
