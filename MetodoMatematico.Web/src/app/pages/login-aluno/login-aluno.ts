import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';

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

  private apiUrl = 'https://localhost:7158/api/Auth';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  entrar(): void {
    if (!this.email.trim() || !this.senha) {
      alert('Preencha seu e-mail e sua senha.');
      return;
    }

    this.carregando = true;

    const dados = {
      email: this.email.trim(),
      senha: this.senha
    };

    this.http.post<any>(`${this.apiUrl}/login-aluno`, dados).subscribe({
      next: (resposta) => {
        if (!resposta.token || !resposta.id) {
          alert('A API não retornou os dados esperados.');
          this.carregando = false;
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
          this.carregando = false;
        });
      },

      error: (erro) => {
        console.error('Erro no login:', erro);

        alert(
          erro.error?.mensagem ||
          erro.error?.message ||
          (typeof erro.error === 'string' ? erro.error : '') ||
          'Não foi possível realizar o login. Verifique seus dados e tente novamente.'
        );

        this.carregando = false;
      }
    });
  }
}