import { HttpClient } from '@angular/common/http';
import { Component, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { mensagemErro } from '../../core/formato';
import { MinhasPublicacoes, Publicacao } from '../minhas-publicacoes/minhas-publicacoes';

interface QuestaoForm {
  chave: number;
  enunciado: string;
  dificuldade: string;
  alternativas: { texto: string }[];
  correta: number | null;
}

@Component({
  selector: 'app-criar-simulado',
  standalone: true,
  imports: [FormsModule, RouterLink, MinhasPublicacoes],
  templateUrl: './criar-simulado.html',
  styleUrls: ['./criar-simulado.css', '../comum.css']
})
export class CriarSimulado {
  titulo = '';
  disciplina = '';
  descricao = '';
  tempo: number | null = 30;

  private proximaChave = 0;

  questoes = signal<QuestaoForm[]>([this.novaQuestao()]);
  editando = signal<{ id: number; questoes: string[] | null } | null>(null);
  salvando = signal(false);

  private lista = viewChild.required(MinhasPublicacoes);
  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  adicionarQuestao(): void {
    this.questoes.update(lista => [...lista, this.novaQuestao()]);
  }

  removerQuestao(questao: QuestaoForm): void {
    this.questoes.update(lista => lista.filter(q => q !== questao));
  }

  removerAlternativa(questao: QuestaoForm, indice: number): void {
    questao.alternativas.splice(indice, 1);
    if (questao.correta === indice) questao.correta = null;
    else if (questao.correta !== null && questao.correta > indice) questao.correta--;
  }

  async salvar(): Promise<void> {
    if (this.salvando()) return;

    const problema = this.validar();
    if (problema) {
      this.avisos.erro(problema);
      return;
    }

    const novo = !this.editando();

    if (novo && !(await this.avisos.confirmar({
      titulo: 'Publicar simulado',
      texto: `"${this.titulo.trim()}" ficará disponível para todos os alunos. Depois de salvas, as questões não podem ser alteradas.`,
      acao: 'Publicar'
    }))) return;

    const dados = {
      titulo: this.titulo.trim(),
      materia: this.disciplina.trim(),
      descricao: this.descricao.trim() || null,
      tempoMinutos: this.tempo
    };

    this.salvando.set(true);
    try {
      if (novo) {
        const { id } = await firstValueFrom(this.http.post<{ id: number }>(apiUrl('/Simulados'), dados));
        // A partir daqui o simulado existe: uma nova tentativa só envia o que faltar.
        this.editando.set({ id, questoes: [] });
      } else {
        await firstValueFrom(this.http.put(apiUrl(`/Simulados/${this.editando()!.id}`), dados));
      }

      await this.enviarQuestoes(this.editando()!.id);

      this.avisos.sucesso(novo ? 'Simulado publicado.' : 'Simulado atualizado.');
      this.limpar();
    } catch (erro) {
      const faltam = this.questoes().length;
      this.avisos.erro(mensagemErro(erro) + (this.editando() && faltam
        ? ` O simulado foi criado, mas falta gravar ${faltam} questão(ões). Tente salvar novamente.`
        : ''));
    } finally {
      this.salvando.set(false);
      await this.lista().carregar();
    }
  }

  async editar(item: Publicacao): Promise<void> {
    if (this.salvando()) return;

    this.titulo = item.titulo;
    this.disciplina = item.materia ?? '';
    this.descricao = item.descricao ?? '';
    this.tempo = item.tempoMinutos ?? 30;
    this.questoes.set([]);
    this.editando.set({ id: item.id, questoes: null });
    window.scrollTo({ top: 0, behavior: 'smooth' });

    // A API só devolve as questões de simulados publicados.
    if (!item.publicado) return;
    try {
      const simulado = await firstValueFrom(
        this.http.get<{ questoes: { enunciado: string }[] }>(apiUrl(`/Simulados/${item.id}`))
      );
      this.editando.update(atual => atual?.id === item.id
        ? { ...atual, questoes: simulado.questoes.map(q => q.enunciado) }
        : atual);
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro, 'Não foi possível carregar as questões do simulado.'));
    }
  }

  limpar(): void {
    this.editando.set(null);
    this.titulo = this.disciplina = this.descricao = '';
    this.tempo = 30;
    this.questoes.set([this.novaQuestao()]);
  }

  private async enviarQuestoes(simuladoId: number): Promise<void> {
    for (const questao of this.questoes()) {
      await firstValueFrom(this.http.post(apiUrl('/Simulados/questoes'), {
        simuladoId,
        enunciado: questao.enunciado.trim(),
        dificuldade: questao.dificuldade,
        alternativas: questao.alternativas.map((a, i) => ({
          texto: a.texto.trim(),
          correta: i === questao.correta
        }))
      }));
      this.removerQuestao(questao);
      this.editando.update(atual => atual &&
        { ...atual, questoes: [...(atual.questoes ?? []), questao.enunciado.trim()] });
    }
  }

  private validar(): string | null {
    if (!this.titulo.trim() || !this.disciplina.trim()) return 'Preencha o nome do simulado e a disciplina.';

    if (!this.tempo || !Number.isInteger(this.tempo) || this.tempo < 1 || this.tempo > 180) {
      return 'O tempo de duração deve ser de 1 a 180 minutos.';
    }

    if (!this.editando() && !this.questoes().length) return 'Adicione pelo menos uma questão.';

    for (const [i, q] of this.questoes().entries()) {
      if (!q.enunciado.trim()) return `Escreva o enunciado da nova questão ${i + 1}.`;
      if (q.alternativas.some(a => !a.texto.trim())) return `Preencha todas as alternativas da nova questão ${i + 1}.`;
      if (q.correta === null) return `Marque a alternativa correta da nova questão ${i + 1}.`;
    }

    return null;
  }

  private novaQuestao(): QuestaoForm {
    return {
      chave: ++this.proximaChave,
      enunciado: '',
      dificuldade: 'Fácil',
      alternativas: [{ texto: '' }, { texto: '' }, { texto: '' }, { texto: '' }],
      correta: null
    };
  }
}
