import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { dataHora, mensagemErro } from '../../core/formato';
import { PlayerVideo } from '../../core/player-video.component';

export interface Publicacao {
  id: number;
  titulo: string;
  materia: string | null;
  assunto?: string | null;
  publicado: boolean;
  dataPublicacao?: string;
  dataCriacao?: string;
  // Conteúdos
  texto?: string;
  // Videoaulas
  urlVideo?: string;
  // Simulados
  descricao?: string | null;
  tempoMinutos?: number;
}

/** Lista as publicações do monitor conectado, com edição e ocultação. */
@Component({
  selector: 'app-minhas-publicacoes',
  standalone: true,
  imports: [PlayerVideo],
  templateUrl: './minhas-publicacoes.html',
  styleUrls: ['../publicar-conteudo/publicar-conteudo.css', '../comum.css', './minhas-publicacoes.css']
})
export class MinhasPublicacoes implements OnInit {
  /** Recurso da API. Ex.: /Conteudos */
  recurso = input.required<string>();
  /** Rota da listagem do monitor: "minhas" ou "meus". */
  listagem = input('minhas');
  titulo = input.required<string>();

  editar = output<Publicacao>();

  itens = signal<Publicacao[]>([]);
  carregando = signal(true);
  erro = signal('');
  ocultando = signal<number | null>(null);
  assistindo = signal<number | null>(null);

  dataHora = dataHora;

  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  ngOnInit(): void {
    this.carregar();
  }

  async carregar(): Promise<void> {
    this.erro.set('');
    try {
      this.itens.set(await firstValueFrom(
        this.http.get<Publicacao[]>(apiUrl(`${this.recurso()}/${this.listagem()}`))
      ));
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar suas publicações.'));
    } finally {
      this.carregando.set(false);
    }
  }

  async ocultar(item: Publicacao): Promise<void> {
    if (this.ocultando() !== null) return;

    const confirmado = await this.avisos.confirmar({
      titulo: 'Ocultar publicação',
      texto: `"${item.titulo}" deixará de aparecer para os alunos. Somente o administrador poderá publicá-la de novo.`,
      acao: 'Ocultar',
      perigo: true
    });
    if (!confirmado) return;

    this.ocultando.set(item.id);
    try {
      await firstValueFrom(this.http.delete(apiUrl(`${this.recurso()}/${item.id}`)));
      this.avisos.sucesso('Publicação ocultada.');
      await this.carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.ocultando.set(null);
    }
  }

  alternarVideo(id: number): void {
    this.assistindo.update(atual => atual === id ? null : id);
  }
}
