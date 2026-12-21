
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-jogos',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './jogos.html',
  styleUrl: './jogos.css'
})
export class Jogos {
  jogos = [
    'Desafio das operações',
    'Mestre das frações',
    'Desafio da tabuada'
  ];
}
