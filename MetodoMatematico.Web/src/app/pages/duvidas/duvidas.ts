
import { CommonModule } from '@angular/common';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-duvidas',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './duvidas.html',
  styleUrl: './duvidas.css'
})
export class Duvidas {
  pergunta = '';
  enviando = false;
  mensagem = '';
  erro = '';

  constructor(private http: HttpClient) {}

  enviar(): void {
    this.mensagem = '';
    this.erro = '';

    if (!this.pergunta.trim()) {
      this.erro = 'Digite sua dúvida antes de enviar.';
      return;
    }

    const token = localStorage.getItem('token');
    const perfil = localStorage.getItem('perfil');

    if (!token || perfil !== 'Aluno') {
      this.erro = 'Entre com sua conta de aluno para enviar dúvidas.';
      return;
    }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.enviando = true;

    this.http.post(
      '/api/Duvidas',
      { pergunta: this.pergunta.trim() },
      { headers }
    ).subscribe({
      next: () => {
        this.mensagem = 'Sua dúvida foi enviada com sucesso!';
        this.pergunta = '';
        this.enviando = false;
      },

      error: (erro: HttpErrorResponse) => {
        this.enviando = false;

        if (erro.status === 401) {
          this.erro = 'Sua sessão expirou. Entre novamente.';
        } else if (erro.status === 403) {
          this.erro = 'Somente alunos podem enviar dúvidas.';
        } else if (erro.status === 0) {
          this.erro = 'Não foi possível conectar à API.';
        } else {
          this.erro =
            typeof erro.error === 'string'
              ? erro.error
              : erro.error?.mensagem ||
                'Não foi possível enviar sua dúvida.';
        }
      }
    });
  }
}
