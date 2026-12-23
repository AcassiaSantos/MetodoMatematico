import { HttpClient } from '@angular/common/http';
import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { dataHora, duracao, mensagemErro } from '../../core/formato';

interface Simulado {
  id: number;
  titulo: string;
  descricao: string | null;
  materia: string | null;
  tempoMinutos: number;
  questoes: {
    id: number;
    enunciado: string;
    dificuldade: string;
    alternativas: { id: number; texto: string }[];
  }[];
}

interface Tentativa {
  id: number;
  simuladoId: number;
  tituloSimulado?: string | null;
  acertos: number;
  erros: number;
  pontuacao: number;
  tempoGastoSegundos: number;
  dataRealizacao: string;
}

@Component({
  selector: 'app-simulados',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './simulados.html',
  styleUrls: ['./simulados.css', '../comum.css']
})
export class Simulados implements OnInit, OnDestroy {
  simulados = signal<Simulado[]>([]);
  historico = signal<Tentativa[]>([]);
  carregando = signal(true);
  erro = signal('');

  abrindo = signal<number | null>(null);
  prova = signal<Simulado | null>(null);
  /** Alternativa escolhida em cada questão. */
  respostas = signal<Record<number, number>>({});
  restante = signal(0);
  esgotado = signal(false);
  enviando = signal(false);
  resultado = signal<Tentativa | null>(null);

  respondidas = computed(() => Object.keys(this.respostas()).length);
  completa = computed(() => this.respondidas() === this.prova()?.questoes.length);

  dataHora = dataHora;
  duracao = duracao;

  private inicio = 0;
  private relogio?: ReturnType<typeof setInterval>;
  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  ngOnInit(): void {
    this.carregar();
  }

  ngOnDestroy(): void {
    clearInterval(this.relogio);
  }

  async carregar(): Promise<void> {
    this.erro.set('');
    try {
      const [simulados, historico] = await Promise.all([
        firstValueFrom(this.http.get<Simulado[]>(apiUrl('/Simulados'))),
        firstValueFrom(this.http.get<Tentativa[]>(apiUrl('/Simulados/historico')))
      ]);
      this.simulados.set(simulados);
      this.historico.set(historico);
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar os simulados.'));
    } finally {
      this.carregando.set(false);
    }
  }

  async iniciar(id: number): Promise<void> {
    if (this.abrindo() !== null) return;

    this.abrindo.set(id);
    try {
      const simulado = await firstValueFrom(this.http.get<Simulado>(apiUrl(`/Simulados/${id}`)));

      if (!simulado.questoes.length) {
        this.avisos.erro('Este simulado ainda não possui questões.');
        return;
      }

      simulado.questoes.sort((a, b) => a.id - b.id);
      simulado.questoes.forEach(q => q.alternativas.sort((a, b) => a.id - b.id));

      this.respostas.set({});
      this.resultado.set(null);
      this.esgotado.set(false);
      this.prova.set(simulado);
      this.iniciarTempo(simulado.tempoMinutos * 60);
      window.scrollTo({ top: 0 });
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.abrindo.set(null);
    }
  }

  escolher(questaoId: number, alternativaId: number): void {
    this.respostas.update(atual => ({ ...atual, [questaoId]: alternativaId }));
  }

  async enviar(): Promise<void> {
    const prova = this.prova();
    if (!prova || this.enviando()) return;

    // A API só corrige provas com todas as questões respondidas.
    if (!this.completa()) {
      this.avisos.erro(`Responda todas as questões. Faltam ${prova.questoes.length - this.respondidas()}.`);
      return;
    }

    const limite = prova.tempoMinutos * 60;
    const gasto = Math.min(limite, Math.round((Date.now() - this.inicio) / 1000));

    this.enviando.set(true);
    try {
      this.resultado.set(await firstValueFrom(
        this.http.post<Tentativa>(apiUrl('/Simulados/corrigir'), {
          simuladoId: prova.id,
          tempoGastoSegundos: gasto,
          respostas: Object.entries(this.respostas()).map(([questaoId, alternativaId]) => ({
            questaoId: Number(questaoId),
            alternativaId
          }))
        })
      ));
      clearInterval(this.relogio);
      window.scrollTo({ top: 0 });
      await this.carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro, 'Não foi possível enviar suas respostas.'));
    } finally {
      this.enviando.set(false);
    }
  }

  async desistir(): Promise<void> {
    const confirmado = await this.avisos.confirmar({
      titulo: 'Sair do simulado',
      texto: 'Suas respostas serão perdidas e nenhum resultado será registrado.',
      acao: 'Sair',
      perigo: true
    });
    if (confirmado && !this.enviando() && !this.resultado()) this.fechar();
  }

  fechar(): void {
    clearInterval(this.relogio);
    this.prova.set(null);
    this.resultado.set(null);
  }

  private iniciarTempo(segundos: number): void {
    clearInterval(this.relogio);
    this.inicio = Date.now();
    this.restante.set(segundos);

    // Calculado pelo relógio: continua certo mesmo se a aba ficar em segundo plano.
    this.relogio = setInterval(() => {
      this.restante.set(Math.max(0, Math.ceil(segundos - (Date.now() - this.inicio) / 1000)));

      if (this.restante() === 0) {
        clearInterval(this.relogio);
        this.esgotado.set(true);
        this.avisos.responder(null);
        if (this.completa()) this.enviar();
      }
    }, 500);
  }
}
