
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-login-aluno',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login-aluno.html',
  styleUrl: './login-aluno.css'
})
export class LoginAluno {
  email = '';
  senha = '';
  carregando = false;
  erro = '';

  private readonly apiUrl = '/api/Auth';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  entrar(): void {
    this.erro = '';

    if (!this.email.trim() || !this.senha) {
      this.erro = 'Preencha seu e-mail e sua senha.';
      return;
    }

    this.carregando = true;

    const dados = {
      email: this.email.trim(),
      senha: this.senha
    };

    this.http.post<any>(
      `${this.apiUrl}/login-aluno`,
      dados
    ).subscribe({
      next: (resposta) => {
        if (!resposta?.token || !resposta?.id) {
          this.erro = 'A API não retornou os dados esperados.';
          this.carregando = false;
          return;
        }

        localStorage.setItem('token', resposta.token);
        localStorage.setItem('alunoId', resposta.id.toString());
        localStorage.setItem('alunoNome', resposta.nome || '');
        localStorage.setItem('alunoEmail', resposta.email || this.email);
        localStorage.setItem('perfil', resposta.perfil || 'Aluno');

        this.router.navigateByUrl('/painel-aluno').then(navegou => {
          this.carregando = false;

          if (!navegou) {
            this.erro = 'Não foi possível abrir o painel do aluno.';
          }
        });
      },

      error: (erro: HttpErrorResponse) => {
        console.error('Erro no login do aluno:', erro);

        this.carregando = false;

        if (erro.status === 401) {
          this.erro = 'E-mail ou senha incorretos.';
        } else if (erro.status === 0) {
          this.erro = 'Não foi possível conectar à API. Verifique se ela está funcionando.';
        } else {
          this.erro =
            erro.error?.mensagem ||
            erro.error?.message ||
            erro.error?.title ||
            'Não foi possível realizar o login.';
        }
      }
    });
  }
}
