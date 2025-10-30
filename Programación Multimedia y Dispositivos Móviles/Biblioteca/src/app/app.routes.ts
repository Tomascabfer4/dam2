import { Routes } from '@angular/router';
import { InicioComponentComponent } from './inicio/inicio.component';
import { AutoresComponent } from './autores/autores.component';
import { LibrosComponent } from './libros/libros.component';
import { ConsultaComponent } from './consulta/consulta.component';

export const routes: Routes = [
    { path: '', redirectTo: '/Inicio', pathMatch: 'full' },
    { path: 'Inicio', component: InicioComponentComponent },
    { path: 'Autores', component: AutoresComponent },
    { path: 'Libros', component: LibrosComponent },
    { path: 'Consulta', component: ConsultaComponent }
];
