import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { dataHora, mensagemErro } from '../../core/formato';
import { Duvida } from '../duvidas/duvidas';

@Component({
  selector: 'app-responder-duvidas',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './responder-duvidas.html',
  styleUrls: ['./responder-duvidas.css', '../comum.css']
})
export class ResponderDuvidas implements OnInit {
  duvidas = signal<Duvida[]>([]);
  carregando = signal(true);
  erro = signal('');
  enviando = signal<number | null>(null);
  mostrarRespondidas = signal(false);

  /** Rascunho de resposta de cada dúvida. */
  respostas: Record<number, string> = {};

  pendentes = computed(() => this.duvidas().filter(d => !d.respondida));
  respondidas = computed(() => this.duvidas().filter(d => d.respondida));
  visiveis = computed(() => this.mostrarRespondidas() ? this.respondidas() : this.pendentes());

  dataHora = dataHora;

  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  ngOnInit(): void {
    this.carregar();
  }

  async carregar(): Promise<void> {
    this.erro.set('');
    try {
      this.duvidas.set(await firstValueFrom(this.http.get<Duvida[]>(apiUrl('/Duvidas'))));
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar as dúvidas.'));
    } finally {
      this.carregando.set(false);
    }
  }

  async responder(duvida: Duvida): Promise<void> {
    if (this.enviando() !== null) return;

    const texto = this.respostas[duvida.id]?.trim();
    if (!texto) {
      this.avisos.erro('Digite uma resposta.');
      return;
    }

    this.enviando.set(duvida.id);
    try {
      await firstValueFrom(this.http.post(apiUrl(`/Duvidas/${duvida.id}/respostas`), { texto }));
      delete this.respostas[duvida.id];
      this.avisos.sucesso('Resposta enviada ao aluno.');
      await this.carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.enviando.set(null);
    }
  }
}
