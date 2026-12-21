import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-painel-monitor',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './painel-monitor.html',
  styleUrl: './painel-monitor.css'
})
export class PainelMonitor {
  monitorNome = localStorage.getItem('monitorNome') || 'Monitor';

  constructor(private router: Router) {}

  sair(): void {
    localStorage.clear();
    this.router.navigate(['/login-monitor']);
  }
}