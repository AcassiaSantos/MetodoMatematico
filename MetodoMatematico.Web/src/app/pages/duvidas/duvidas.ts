
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-duvidas',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './duvidas.html',
  styleUrl: './duvidas.css'
})
export class Duvidas {
  pergunta = '';

  enviar(): void {
    if (!this.pergunta.trim()) {
      alert('Digite sua dúvida.');
      return;
    }

    alert('Sua dúvida será enviada quando a API estiver conectada.');
  }
}
