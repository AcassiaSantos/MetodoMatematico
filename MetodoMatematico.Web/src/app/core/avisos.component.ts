import { Component, ElementRef, afterRenderEffect, inject, viewChild } from '@angular/core';
import { Avisos } from './avisos';

@Component({
  selector: 'app-avisos',
  standalone: true,
  templateUrl: './avisos.component.html',
  styleUrl: './avisos.component.css'
})
export class AvisosComponent {
  avisos = inject(Avisos);

  private modal = viewChild.required<ElementRef<HTMLDialogElement>>('modal');

  constructor() {
    afterRenderEffect(() => {
      const aberto = this.avisos.dialogo() !== null;
      const modal = this.modal().nativeElement;

      if (aberto && !modal.open) modal.showModal();
      if (!aberto && modal.open) modal.close();
    });
  }

  confirmar(evento: Event, texto: string): void {
    evento.preventDefault();
    if (this.avisos.dialogo()?.campo && !texto.trim()) return;
    this.avisos.responder(texto.trim());
  }

  // Tecla Esc
  cancelar(evento: Event): void {
    evento.preventDefault();
    this.avisos.responder(null);
  }
}
