import { HttpClient } from '@angular/common/http';
import { Component, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { mensagemErro } from '../../core/formato';
import { MinhasPublicacoes, Publicacao } from '../minhas-publicacoes/minhas-publicacoes';

@Component({
  selector: 'app-publicar-conteudo',
  standalone: true,
  imports: [FormsModule, RouterLink, MinhasPublicacoes],
  templateUrl: './publicar-conteudo.html',
  styleUrls: ['./publicar-conteudo.css', '../comum.css']
})
export class PublicarConteudo {
  titulo = '';
  disciplina = '';
  assunto = '';
  conteudo = '';

  editando = signal<Publicacao | null>(null);
  salvando = signal(false);

  private lista = viewChild.required(MinhasPublicacoes);
  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  async salvar(): Promise<void> {
    if (this.salvando()) return;

    if (!this.titulo.trim() || !this.disciplina.trim() || !this.conteudo.trim()) {
      this.avisos.erro('Preencha o título, a disciplina e o conteúdo.');
      return;
    }

    const editando = this.editando();

    if (!editando && !(await this.avisos.confirmar({
      titulo: 'Publicar conteúdo',
      texto: `"${this.titulo.trim()}" ficará disponível para todos os alunos.`,
      acao: 'Publicar'
    }))) return;

    const dados = {
      titulo: this.titulo.trim(),
      materia: this.disciplina.trim(),
      assunto: this.assunto.trim() || null,
      texto: this.conteudo.trim()
    };

    this.salvando.set(true);
    try {
      await firstValueFrom(editando
        ? this.http.put(apiUrl(`/Conteudos/${editando.id}`), dados)
        : this.http.post(apiUrl('/Conteudos'), dados));

      this.avisos.sucesso(editando ? 'Conteúdo atualizado.' : 'Conteúdo publicado.');
      this.limpar();
      await this.lista().carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.salvando.set(false);
    }
  }

  editar(item: Publicacao): void {
    this.editando.set(item);
    this.titulo = item.titulo;
    this.disciplina = item.materia ?? '';
    this.assunto = item.assunto ?? '';
    this.conteudo = item.texto ?? '';
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  limpar(): void {
    this.editando.set(null);
    this.titulo = this.disciplina = this.assunto = this.conteudo = '';
  }
}
