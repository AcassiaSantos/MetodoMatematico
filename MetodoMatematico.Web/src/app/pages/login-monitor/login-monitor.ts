
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';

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

  private apiUrl = 'https://localhost:7158/api/Auth';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  entrar(): void {
    if (!this.email || !this.senha) {
      alert('Preencha seu e-mail e sua senha.');
      return;
    }

    this.http.post<any>(`${this.apiUrl}/login-monitor`, {
      email: this.email,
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
        alert(erro.error?.mensagem || 'E-mail ou senha inválidos.');
      }
    });
  }
}
