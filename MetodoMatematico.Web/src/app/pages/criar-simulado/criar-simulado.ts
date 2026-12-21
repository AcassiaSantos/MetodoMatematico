
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-criar-simulado',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './criar-simulado.html',
  styleUrl: './criar-simulado.css'
})
export class CriarSimulado {
  titulo = '';
  disciplina = '';
  descricao = '';
  tempo = 30;

  criar(): void {
    if (!this.titulo || !this.disciplina) {
      alert('Preencha o título e a disciplina.');
      return;
    }
    alert('Simulado preparado. A criação será conectada à API.');
  }
}
