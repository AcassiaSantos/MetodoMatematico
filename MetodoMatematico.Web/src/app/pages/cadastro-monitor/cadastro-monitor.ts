
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';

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
  carregando = false;

  private apiUrl = 'https://localhost:7158/api/Auth/cadastro-monitor';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  cadastrar(): void {
    if (this.carregando) return;

    if (!this.nome.trim() || !this.celular.trim() ||
        !this.email.trim() || !this.senha || !this.confirmarSenha) {
      alert('Preencha todos os campos.');
      return;
    }

    if (this.senha !== this.confirmarSenha) {
      alert('As senhas não coincidem.');
      return;
    }

    if (!this.aceitouTermos) {
      alert('Aceite os termos para continuar.');
      return;
    }

    this.carregando = true;

    const dados = {
      nome: this.nome.trim(),
      celular: this.celular.trim(),
      email: this.email.trim(),
      senha: this.senha,
      aceitouTermos: true
    };

    this.http.post(this.apiUrl, dados).subscribe({
      next: () => {
        alert('Monitor cadastrado com sucesso!');
        this.router.navigate(['/login-monitor']);
      },
      error: (erro) => {
        console.error('Erro no cadastro do monitor:', erro);

        const mensagem = typeof erro.error === 'string'
          ? erro.error
          : erro.error?.mensagem || erro.error?.title ||
            'Não foi possível cadastrar. Verifique se a API está funcionando.';

        alert(mensagem);
        this.carregando = false;
      }
    });
  }
}
