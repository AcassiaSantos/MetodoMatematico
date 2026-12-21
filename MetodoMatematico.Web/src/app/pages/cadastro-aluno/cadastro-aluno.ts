
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-cadastro-aluno',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './cadastro-aluno.html',
  styleUrl: './cadastro-aluno.css'
})
export class CadastroAluno {
  nome = '';
  email = '';
  senha = '';
  confirmarSenha = '';
  aceitouTermos = false;
  carregando = false;

  private apiUrl = 'https://localhost:7158/api/Auth/cadastro-aluno';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  cadastrar(): void {
    if (this.carregando) return;

    if (!this.nome.trim() || !this.email.trim() ||
        !this.senha || !this.confirmarSenha) {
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
      email: this.email.trim(),
      senha: this.senha,
      aceitouTermos: true
    };

    this.http.post(this.apiUrl, dados).subscribe({
      next: () => {
        alert('Aluno cadastrado com sucesso!');
        this.router.navigate(['/login-aluno']);
      },
      error: (erro) => {
        console.error('Erro no cadastro do aluno:', erro);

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
