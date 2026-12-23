import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { dataHora, mensagemErro } from '../../core/formato';

interface Partida {
  id: number;
  pontuacao: number;
  acertos: number;
  erros: number;
  nivel: string;
  dataPartida: string;
}

@Component({
  selector: 'app-jogos',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './jogos.html',
  styleUrls: ['./jogos.css', '../comum.css']
})
export class Jogos implements OnInit, OnDestroy {
  private http = inject(HttpClient);
  private tela = inject(ChangeDetectorRef);
  private relogio?: ReturnType<typeof setInterval>;
  tempo = 15;

  jogos = [
    'Desafio das operações',
    'Mestre das frações',
    'Desafio da tabuada'
  ];

  jogoAtual = '';
  rodada = 0;
  pontos = 0;
  acertos = 0;
  pergunta = '';
  correta = 0;
  opcoes: number[] = [];
  escolha: number | null = null;

  historico = signal<Partida[]>([]);
  carregando = signal(true);
  erroHistorico = signal('');
  registro = signal<'salvando' | 'salvo' | 'falhou' | null>(null);
  erroRegistro = signal('');

  dataHora = dataHora;

  ngOnInit() {
    this.carregarHistorico();
  }

  async carregarHistorico() {
    this.erroHistorico.set('');
    try {
      this.historico.set(await firstValueFrom(
        this.http.get<Partida[]>(apiUrl(`/Jogos/historico/${localStorage.getItem('alunoId')}`))
      ));
    } catch (erro) {
      this.erroHistorico.set(mensagemErro(erro, 'Não foi possível carregar seu histórico.'));
    } finally {
      this.carregando.set(false);
    }
  }

  async registrar() {
    if (this.registro() === 'salvando' || this.registro() === 'salvo') return;

    this.registro.set('salvando');
    try {
      await firstValueFrom(this.http.post(apiUrl('/Jogos'), {
        pontuacao: this.pontos,
        acertos: this.acertos,
        erros: 10 - this.acertos,
        // A API não tem um campo para o jogo; ele é identificado pelo nível.
        nivel: this.jogoAtual
      }));
      this.registro.set('salvo');
      await this.carregarHistorico();
    } catch (erro) {
      this.erroRegistro.set(mensagemErro(erro, 'Não foi possível salvar o resultado.'));
      this.registro.set('falhou');
    }
  }

  comecar(jogo: string) {
    this.jogoAtual = jogo;
    this.rodada = 1;
    this.pontos = 0;
    this.acertos = 0;
    this.registro.set(null);
    this.novaPergunta();
  }

  responder(valor: number) {
    if (this.escolha !== null) return;
    clearInterval(this.relogio);
    this.escolha = valor;
    if (valor === this.correta) {
      this.pontos += 10;
      this.acertos++;
    }
  }

  avancar() {
    this.rodada++;
    if (this.rodada <= 10) this.novaPergunta();
    else this.registrar();
  }

  private iniciarTempo() {
    clearInterval(this.relogio);
    this.tempo = 15;
    this.relogio = setInterval(() => {
      this.tempo--;
      if (this.tempo === 0) this.responder(-1); // -1 = tempo esgotado
      this.tela.markForCheck();
    }, 1000);
  }

  ngOnDestroy() {
    clearInterval(this.relogio);
  }

  voltar() {
    clearInterval(this.relogio);
    this.jogoAtual = '';
  }

  private sortear(max: number) {
    return Math.floor(Math.random() * max) + 1;
  }

  private novaPergunta() {
    if (this.jogoAtual === 'Mestre das frações') {
      const d = this.sortear(4) + 1;          // denominador de 2 a 5
      const n = this.sortear(d - 1);          // numerador menor que o denominador
      const total = d * this.sortear(10);     // garante resultado inteiro
      this.pergunta = `Quanto é ${n}/${d} de ${total}?`;
      this.correta = (total / d) * n;
    } else if (this.jogoAtual === 'Desafio da tabuada') {
      const a = this.sortear(10);
      const b = this.sortear(10);
      this.pergunta = `${a} × ${b} = ?`;
      this.correta = a * b;
    } else {
      let a = this.sortear(50);
      let b = this.sortear(50);
      const soma = this.sortear(2) === 1;
      if (!soma && b > a) [a, b] = [b, a];
      this.pergunta = `${a} ${soma ? '+' : '-'} ${b} = ?`;
      this.correta = soma ? a + b : a - b;
    }

    const conjunto = new Set([this.correta]);
    while (conjunto.size < 4) {
      const errada = this.correta + this.sortear(9) - 5;
      if (errada >= 0) conjunto.add(errada);
    }
    this.opcoes = [...conjunto].sort(() => Math.random() - 0.5);
    this.escolha = null;
    this.iniciarTempo();
  }
}