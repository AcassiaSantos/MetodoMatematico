import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { apiUrl as buildApiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';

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
  carregando = signal(false);

  private apiUrl = buildApiUrl('/Auth');

  constructor(
    private http: HttpClient,
    private router: Router,
    private avisos: Avisos
  ) {}

  entrar(): void {
    if (!this.email.trim() || !this.senha) {
      this.avisos.erro('Preencha seu e-mail e sua senha.');
      return;
    }

    this.carregando.set(true);

    const dados = {
      email: this.email.trim(),
      senha: this.senha
    };

    this.http.post<any>(`${this.apiUrl}/login-aluno`, dados).subscribe({
      next: (resposta) => {
        if (!resposta.token || !resposta.id) {
          this.avisos.erro('A API não retornou os dados esperados.');
          this.carregando.set(false);
          return;
        }

        localStorage.setItem('token', resposta.token);
        localStorage.setItem('alunoId', resposta.id.toString());
        localStorage.setItem('alunoNome', resposta.nome);
        localStorage.setItem('alunoEmail', resposta.email);
        localStorage.setItem('perfil', resposta.perfil);

        this.router.navigateByUrl('/painel-aluno').then(navegou => {
          if (!navegou) {
            console.error('A navegação para /painel-aluno foi bloqueada.');
          }
          this.carregando.set(false);
        });
      },

      error: (erro) => {
        console.error('Erro no login:', erro);

        this.avisos.erro(
          erro.error?.mensagem ||
          erro.error?.message ||
          (typeof erro.error === 'string' ? erro.error : '') ||
          'Não foi possível realizar o login. Verifique seus dados e tente novamente.'
        );

        this.carregando.set(false);
      }
    });
  }
}