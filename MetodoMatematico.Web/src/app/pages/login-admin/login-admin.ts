import { CommonModule } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

interface AdminLoginResposta {
  token?: string;
  nome?: string;
  perfil?: string;
  email?: string;
}

@Component({
  selector: 'app-login-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login-admin.html',
  styleUrl: './login-admin.css'
})
export class LoginAdmin {
  email = '';
  senha = '';
  carregando = false;
  erro = '';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  entrar(): void {
    this.erro = '';

    if (!this.email.trim() || !this.senha) {
      this.erro = 'Informe seu e-mail e sua senha.';
      return;
    }

    this.carregando = true;

    this.http.post<AdminLoginResposta>(
      '/api/AdminAuth/login',
      {
        email: this.email.trim(),
        senha: this.senha
      }
    ).subscribe({
      next: (resposta) => {
        this.carregando = false;

        if (!resposta || !resposta.token) {
          this.erro = 'A API não retornou um token válido.';
          return;
        }

        if (
          resposta.perfil &&
          resposta.perfil.toLowerCase() !== 'administrador'
        ) {
          this.erro = 'Esta conta não possui acesso administrativo.';
          return;
        }

        localStorage.setItem('token', resposta.token);
        localStorage.setItem('perfil', resposta.perfil || 'Administrador');
        localStorage.setItem(
          'adminNome',
          resposta.nome || 'Administrador'
        );

        this.router.navigate(['/painel-admin']);
      },

      error: (erro: HttpErrorResponse) => {
        this.carregando = false;

        if (erro.status === 401) {
          this.erro = 'E-mail ou senha incorretos.';
        } else if (erro.status === 0) {
          this.erro = 'Não foi possível conectar à API. Verifique se ela está em execução.';
        } else if (erro.status === 404) {
          this.erro = 'Endpoint de login administrativo não encontrado.';
        } else {
          this.erro =
            typeof erro.error === 'string'
              ? erro.error
              : erro.error?.message || 'Não foi possível realizar o login.';
        }
      }
    });
  }
}
