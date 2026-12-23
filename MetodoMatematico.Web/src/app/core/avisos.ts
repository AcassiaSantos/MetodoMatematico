import { Injectable, signal } from '@angular/core';

export interface Mensagem {
  id: number;
  tipo: 'sucesso' | 'erro';
  texto: string;
}

export interface OpcoesDialogo {
  titulo: string;
  texto: string;
  acao: string;
  perigo?: boolean;
}

export interface Dialogo extends OpcoesDialogo {
  /** Rótulo do campo de texto obrigatório, quando houver. */
  campo?: string;
  concluir: (resposta: string | null) => void;
}

/** Mensagens e modais do sistema, no lugar de alert, confirm e prompt. */
@Injectable({ providedIn: 'root' })
export class Avisos {
  mensagens = signal<Mensagem[]>([]);
  dialogo = signal<Dialogo | null>(null);

  private proximoId = 0;

  sucesso(texto: string): void {
    this.mostrar('sucesso', texto);
  }

  erro(texto: string): void {
    this.mostrar('erro', texto);
  }

  fechar(id: number): void {
    this.mensagens.update(lista => lista.filter(m => m.id !== id));
  }

  async confirmar(opcoes: OpcoesDialogo): Promise<boolean> {
    return (await this.abrir(opcoes)) !== null;
  }

  /** Devolve o texto digitado ou null, se a pessoa cancelar. */
  pedirTexto(opcoes: OpcoesDialogo & { campo: string }): Promise<string | null> {
    return this.abrir(opcoes);
  }

  responder(resposta: string | null): void {
    const atual = this.dialogo();
    this.dialogo.set(null);
    atual?.concluir(resposta);
  }

  private abrir(opcoes: OpcoesDialogo & { campo?: string }): Promise<string | null> {
    this.responder(null);
    return new Promise(concluir => this.dialogo.set({ ...opcoes, concluir }));
  }

  private mostrar(tipo: Mensagem['tipo'], texto: string): void {
    const id = ++this.proximoId;
    this.mensagens.update(lista => [...lista.filter(m => m.texto !== texto), { id, tipo, texto }]);
    setTimeout(() => this.fechar(id), tipo === 'erro' ? 8000 : 5000);
  }
}
