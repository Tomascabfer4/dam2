import { Routes } from '@angular/router';
import { EquiposComponent } from './equipos/equipos.component';
import { JugadoresComponent } from './jugadores/jugadores.component'; 
import { InicioComponent } from './inicio/inicio.component';

export const routes: Routes = [
    { path: '', redirectTo: '/Inicio', pathMatch: 'full' },
    { path: 'Equipos', component: EquiposComponent },
    { path: 'Inicio', component: InicioComponent },
    { path: 'Jugadores', component: JugadoresComponent }
];
