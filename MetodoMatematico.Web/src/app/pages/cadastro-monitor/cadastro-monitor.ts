
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { apiUrl as buildApiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';

@Component({
  selector: 'app-cadastro-monitor',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './cadastro-monitor.html',
  styleUrl: './cadastro-monitor.css'
})
export class CadastroMonitor {
  nome = '';
  celular = '';
  email = '';
  senha = '';
  confirmarSenha = '';
  aceitouTermos = false;
  carregando = signal(false);

  private apiUrl = buildApiUrl('/Auth/cadastro-monitor');

  constructor(
    private http: HttpClient,
    private router: Router,
    private avisos: Avisos
  ) {}

  cadastrar(): void {
    if (this.carregando()) return;

    if (!this.nome.trim() || !this.celular.trim() ||
        !this.email.trim() || !this.senha || !this.confirmarSenha) {
      this.avisos.erro('Preencha todos os campos.');
      return;
    }

    if (this.senha.length < 8) {
      this.avisos.erro('A senha deve ter pelo menos 8 caracteres.');
      return;
    }

    if (this.senha !== this.confirmarSenha) {
      this.avisos.erro('As senhas não coincidem.');
      return;
    }

    if (!this.aceitouTermos) {
      this.avisos.erro('Aceite os termos para continuar.');
      return;
    }

    this.carregando.set(true);

    const dados = {
      nome: this.nome.trim(),
      celular: this.celular.trim(),
      email: this.email.trim(),
      senha: this.senha,
      aceitouTermos: true
    };

    this.http.post(this.apiUrl, dados).subscribe({
      next: () => {
        this.avisos.sucesso('Monitor cadastrado com sucesso!');
        this.router.navigate(['/login-monitor']);
      },
      error: (erro) => {
        console.error('Erro no cadastro do monitor:', erro);

        const mensagem = typeof erro.error === 'string'
          ? erro.error
          : erro.error?.mensagem || erro.error?.title ||
            'Não foi possível cadastrar. Verifique se a API está funcionando.';

        this.avisos.erro(mensagem);
        this.carregando.set(false);
      }
    });
  }
}
