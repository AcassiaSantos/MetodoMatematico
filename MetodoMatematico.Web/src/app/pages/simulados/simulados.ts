
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-simulados',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './simulados.html',
  styleUrl: './simulados.css'
})
export class Simulados {
  simulados = [
    'Simulado de Matemática Básica',
    'Simulado de Frações',
    'Simulado de Geometria'
  ];
}
