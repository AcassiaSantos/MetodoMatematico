
import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-painel-admin',
  standalone: true,
  templateUrl: './painel-admin.html',
  styleUrl: './painel-admin.css'
})
export class PainelAdmin {
  administradorNome = 'Administrador';

  constructor(private router: Router) {}

  sair(): void {
    localStorage.clear();
    this.router.navigate(['/']);
  }
}
