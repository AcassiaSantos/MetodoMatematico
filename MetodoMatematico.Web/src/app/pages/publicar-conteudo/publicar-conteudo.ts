
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-publicar-conteudo',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './publicar-conteudo.html',
  styleUrl: './publicar-conteudo.css'
})
export class PublicarConteudo {
  titulo = '';
  disciplina = '';
  descricao = '';
  conteudo = '';

  publicar(): void {
    if (!this.titulo || !this.disciplina || !this.conteudo) {
      alert('Preencha os campos obrigatórios.');
      return;
    }
    alert('Formulário preparado. A publicação será conectada à API.');
  }
}
