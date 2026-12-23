import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { apiUrl } from '../../core/api.config';
import { Conta, iniciarSessao } from '../../core/sessao';

@Component({
  selector: 'app-entrar',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './entrar.html',
  styleUrls: ['../login-aluno/login-aluno.css', './entrar.css']
})
export class Entrar {
  email = '';
  senha = '';

  carregando = signal(false);
  erro = signal('');
  contas = signal<Conta[]>([]);

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  entrar(): void {
    if (this.carregando()) return;

    if (!this.email.trim() || !this.senha) {
      this.erro.set('Preencha seu e-mail e sua senha.');
      return;
    }

    this.erro.set('');
    this.carregando.set(true);

    this.http.post<{ contas: Conta[] }>(apiUrl('/Auth/login'), {
      email: this.email.trim(),
      senha: this.senha
    }).subscribe({
      next: ({ contas }) => {
        this.carregando.set(false);

        if (contas.length === 1) {
          this.acessar(contas[0]);
        } else {
          this.contas.set(contas);
        }
      },
      error: (erro) => {
        this.carregando.set(false);
        this.erro.set(
          erro.status === 0
            ? 'Não foi possível conectar à API. Verifique se ela está em execução.'
            : erro.error?.mensagem || 'Não foi possível entrar. Tente novamente.'
        );
      }
    });
  }

  acessar(conta: Conta): void {
    this.router.navigateByUrl(iniciarSessao(conta));
  }

  voltar(): void {
    this.contas.set([]);
    this.senha = '';
  }
}
