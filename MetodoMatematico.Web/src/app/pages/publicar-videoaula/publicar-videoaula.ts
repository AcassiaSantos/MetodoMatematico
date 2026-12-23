import { HttpClient } from '@angular/common/http';
import { Component, ElementRef, OnDestroy, computed, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { mensagemErro } from '../../core/formato';
import { PlayerVideo } from '../../core/player-video.component';
import { identificarVideo } from '../../core/video';
import { MinhasPublicacoes, Publicacao } from '../minhas-publicacoes/minhas-publicacoes';

@Component({
  selector: 'app-publicar-videoaula',
  standalone: true,
  imports: [FormsModule, RouterLink, MinhasPublicacoes, PlayerVideo],
  templateUrl: './publicar-videoaula.html',
  styleUrls: ['./publicar-videoaula.css', '../comum.css']
})
export class PublicarVideoaula implements OnDestroy {
  titulo = '';
  materia = '';
  assunto = '';

  origem = signal<'arquivo' | 'link'>('arquivo');
  link = signal('');
  linkValido = computed(() => {
    const video = identificarVideo(this.link());
    return video !== null && video.tipo !== 'arquivo';
  });

  arquivoVideo = signal<File | null>(null);
  videoPreview = signal<string | null>(null);
  editando = signal<Publicacao | null>(null);
  salvando = signal(false);

  private lista = viewChild.required(MinhasPublicacoes);
  private campoArquivo = viewChild<ElementRef<HTMLInputElement>>('arquivo');
  private http = inject(HttpClient);
  private avisos = inject(Avisos);

  selecionarVideo(event: Event): void {
    const input = event.target as HTMLInputElement;
    const arquivo = input.files?.[0];

    if (!arquivo) return;

    const extensao = arquivo.name.split('.').pop()?.toLowerCase();

    if (!['mp4', 'webm', 'mov', 'avi'].includes(extensao || '')) {
      this.avisos.erro('Selecione um vídeo MP4, WEBM, MOV ou AVI.');
      this.removerVideo();
      return;
    }

    if (arquivo.size > 500 * 1024 * 1024) {
      this.avisos.erro('O vídeo deve ter no máximo 500 MB.');
      this.removerVideo();
      return;
    }

    this.liberarPreview();
    this.arquivoVideo.set(arquivo);
    this.videoPreview.set(URL.createObjectURL(arquivo));
  }

  async salvar(): Promise<void> {
    if (this.salvando()) return;

    const editando = this.editando();
    const porLink = this.origem() === 'link';
    const arquivo = this.arquivoVideo();

    if (!this.titulo.trim()) {
      this.avisos.erro('Informe o título.');
      return;
    }

    if (!editando && !porLink && !arquivo) {
      this.avisos.erro('Escolha um vídeo do seu computador.');
      return;
    }

    if (!editando && porLink && !this.linkValido()) {
      this.avisos.erro('Informe um link https:// de um vídeo do YouTube ou de um arquivo MP4, M4V, WEBM ou OGV.');
      return;
    }

    if (!editando && !(await this.avisos.confirmar({
      titulo: 'Publicar videoaula',
      texto: `"${this.titulo.trim()}" ficará disponível para todos os alunos.`,
      acao: 'Publicar'
    }))) return;

    this.salvando.set(true);
    try {
      if (editando) {
        await firstValueFrom(this.http.put(apiUrl(`/VideoAulas/${editando.id}`), {
          titulo: this.titulo.trim(),
          materia: this.materia.trim() || null,
          assunto: this.assunto.trim() || null
        }));
      } else {
        const dados = new FormData();
        dados.append('Titulo', this.titulo.trim());
        dados.append('Materia', this.materia.trim());
        dados.append('Assunto', this.assunto.trim());
        if (porLink) dados.append('UrlVideo', this.link().trim());
        else dados.append('ArquivoVideo', arquivo!);
        await firstValueFrom(this.http.post(apiUrl('/VideoAulas'), dados));
      }

      this.avisos.sucesso(editando ? 'Videoaula atualizada.' : 'Videoaula publicada.');
      this.limpar();
      await this.lista().carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.salvando.set(false);
    }
  }

  editar(item: Publicacao): void {
    this.removerVideo();
    this.editando.set(item);
    this.titulo = item.titulo;
    this.materia = item.materia ?? '';
    this.assunto = item.assunto ?? '';
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  limpar(): void {
    this.editando.set(null);
    this.titulo = this.materia = this.assunto = '';
    this.link.set('');
    this.removerVideo();
  }

  ngOnDestroy(): void {
    this.liberarPreview();
  }

  private removerVideo(): void {
    this.liberarPreview();
    this.arquivoVideo.set(null);
    const campo = this.campoArquivo()?.nativeElement;
    if (campo) campo.value = '';
  }

  private liberarPreview(): void {
    const url = this.videoPreview();
    if (url) URL.revokeObjectURL(url);
    this.videoPreview.set(null);
  }
}
