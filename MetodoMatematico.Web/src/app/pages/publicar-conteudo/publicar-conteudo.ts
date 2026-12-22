
import { CommonModule } from '@angular/common';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-publicar-conteudo',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './publicar-conteudo.html',
  styleUrl: './publicar-conteudo.css'
})
export class PublicarConteudo {
  titulo = '';
  materia = '';
  assunto = '';
  conteudo = '';

  publicando = false;
  mensagem = '';
  erro = '';

  constructor(private http: HttpClient) {}

  publicar(): void {
    this.mensagem = '';
    this.erro = '';

    if (
      !this.titulo.trim() ||
      !this.materia.trim() ||
      !this.assunto.trim() ||
      !this.conteudo.trim()
    ) {
      this.erro = 'Preencha todos os campos.';
      return;
    }

    if (this.titulo.trim().length > 150) {
      this.erro = 'O título deve ter no máximo 150 caracteres.';
      return;
    }

    const token = localStorage.getItem('token');
    const perfil = localStorage.getItem('perfil');

    if (!token || perfil !== 'Monitor') {
      this.erro = 'Entre com uma conta de monitor para publicar conteúdos.';
      return;
    }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    const dados = {
      titulo: this.titulo.trim(),
      texto: this.conteudo.trim(),
      materia: this.materia.trim(),
      assunto: this.assunto.trim()
    };

    this.publicando = true;

    this.http.post('/api/Conteudos', dados, { headers }).subscribe({
      next: () => {
        this.mensagem = 'Conteúdo publicado com sucesso!';
        this.titulo = '';
        this.materia = '';
        this.assunto = '';
        this.conteudo = '';
        this.publicando = false;
      },
      error: (erro: HttpErrorResponse) => {
        this.publicando = false;

        if (erro.status === 401) {
          this.erro = 'Sua sessão expirou. Entre novamente.';
        } else if (erro.status === 403) {
          this.erro = 'Somente monitores podem publicar conteúdos.';
        } else if (erro.status === 0) {
          this.erro = 'Não foi possível conectar à API.';
        } else {
          this.erro =
            typeof erro.error === 'string'
              ? erro.error
              : erro.error?.mensagem ||
                erro.error?.title ||
                'Não foi possível publicar o conteúdo.';
        }
      }
    });
  }
}
