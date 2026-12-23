
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { apiUrl as buildApiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';

@Component({
  selector: 'app-login-monitor',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login-monitor.html',
  styleUrl: './login-monitor.css'
})
export class LoginMonitor {
  email = '';
  senha = '';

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

    this.http.post<any>(`${this.apiUrl}/login-monitor`, {
      email: this.email.trim(),
      senha: this.senha
    }).subscribe({
      next: (resposta) => {
        localStorage.setItem('token', resposta.token);
        localStorage.setItem('monitorId', resposta.id.toString());
        localStorage.setItem('monitorNome', resposta.nome);
        localStorage.setItem('monitorEmail', resposta.email);
        localStorage.setItem('perfil', resposta.perfil);

        this.router.navigate(['/painel-monitor']);
      },
      error: (erro) => {
        this.avisos.erro(
          erro.error?.mensagem ||
          (typeof erro.error === 'string' ? erro.error : '') ||
          'E-mail ou senha inválidos.'
        );
      }
    });
  }
}
