
import { Component, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-publicar-videoaula',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './publicar-videoaula.html',
  styleUrl: './publicar-videoaula.css'
})
export class PublicarVideoaula implements OnDestroy {

  titulo = '';
  materia = '';
  assunto = '';

  arquivoVideo: File | null = null;
  videoPreview: string | null = null;
  carregando = false;

  private apiUrl = 'https://localhost:7158/api/VideoAulas';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  selecionarVideo(event: Event): void {
    const input = event.target as HTMLInputElement;
    const arquivo = input.files?.[0];

    if (!arquivo) return;

    const extensao = arquivo.name.split('.').pop()?.toLowerCase();

    if (!['mp4', 'webm', 'mov', 'avi'].includes(extensao || '')) {
      alert('Selecione um vídeo MP4, WEBM, MOV ou AVI.');
      input.value = '';
      return;
    }

    if (arquivo.size > 500 * 1024 * 1024) {
      alert('O vídeo deve ter no máximo 500 MB.');
      input.value = '';
      return;
    }

    if (this.videoPreview) {
      URL.revokeObjectURL(this.videoPreview);
    }

    this.arquivoVideo = arquivo;
    this.videoPreview = URL.createObjectURL(arquivo);
  }

  publicar(): void {
    if (!this.titulo || !this.arquivoVideo) {
      alert('Informe o título e escolha um vídeo.');
      return;
    }

    const token = localStorage.getItem('token');

    if (!token) {
      alert('Entre novamente como monitor.');
      this.router.navigate(['/login-monitor']);
      return;
    }

    const dados = new FormData();

    dados.append('Titulo', this.titulo);
    dados.append('Materia', this.materia);
    dados.append('Assunto', this.assunto);
    dados.append('ArquivoVideo', this.arquivoVideo);

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.carregando = true;

    this.http.post(this.apiUrl, dados, { headers }).subscribe({
      next: () => {
        alert('Videoaula publicada com sucesso!');
        this.router.navigate(['/painel-monitor']);
      },
      error: (erro) => {
        console.error(erro);
        alert(erro.error?.mensagem || erro.error || 'Erro ao publicar videoaula.');
        this.carregando = false;
      }
    });
  }

  ngOnDestroy(): void {
    if (this.videoPreview) {
      URL.revokeObjectURL(this.videoPreview);
    }
  }
}
