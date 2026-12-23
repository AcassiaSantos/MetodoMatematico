import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { dataHora, mensagemErro } from '../../core/formato';

export interface Duvida {
  id: number;
  pergunta: string;
  dataEnvio: string;
  respondida: boolean;
  aluno: { id: number; nome: string } | null;
  respostas: {
    id: number;
    texto: string;
    dataResposta: string;
    monitor: { id: number; nome: string } | null;
  }[];
}

@Component({
  selector: 'app-duvidas',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './duvidas.html',
  styleUrls: ['./duvidas.css', '../comum.css']
})
export class Duvidas implements OnInit {
  pergunta = '';

  duvidas = signal<Duvida[]>([]);
  carregando = signal(true);
  erro = signal('');
  enviando = signal(false);

  dataHora = dataHora;

  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  ngOnInit(): void {
    this.carregar();
  }

  async carregar(): Promise<void> {
    this.erro.set('');
    try {
      this.duvidas.set(await firstValueFrom(this.http.get<Duvida[]>(apiUrl('/Duvidas/minhas'))));
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar suas dúvidas.'));
    } finally {
      this.carregando.set(false);
    }
  }

  async enviar(): Promise<void> {
    if (this.enviando()) return;

    const pergunta = this.pergunta.trim();
    if (!pergunta) {
      this.avisos.erro('Digite sua dúvida.');
      return;
    }

    this.enviando.set(true);
    try {
      await firstValueFrom(this.http.post(apiUrl('/Duvidas'), { pergunta }));
      this.pergunta = '';
      this.avisos.sucesso('Dúvida enviada. A resposta aparecerá nesta página.');
      await this.carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.enviando.set(false);
    }
  }
}
