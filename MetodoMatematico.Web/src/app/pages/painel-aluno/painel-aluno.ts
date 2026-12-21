import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-painel-aluno',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './painel-aluno.html',
  styleUrl: './painel-aluno.css'
})
export class PainelAluno {
  alunoNome = localStorage.getItem('alunoNome') || 'Estudante';

  constructor(private router: Router) {}

  sair(): void {
    localStorage.clear();
    this.router.navigate(['/login-aluno']);
  }
}