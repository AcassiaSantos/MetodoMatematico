
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-responder-duvidas',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './responder-duvidas.html',
  styleUrl: './responder-duvidas.css'
})
export class ResponderDuvidas {
  resposta = '';

  responder(): void {
    if (!this.resposta.trim()) {
      alert('Digite uma resposta.');
      return;
    }
    alert('Resposta preparada. O envio será conectado à API.');
  }
}
