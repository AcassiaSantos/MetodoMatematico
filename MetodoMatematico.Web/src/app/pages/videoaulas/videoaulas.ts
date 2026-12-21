
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';

interface VideoAula {
  id: number;
  titulo: string;
  urlVideo: string;
  materia: string | null;
  assunto: string | null;
  dataPublicacao: string;
  nomeMonitor: string;
}

@Component({
  selector: 'app-videoaulas',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './videoaulas.html',
  styleUrl: './videoaulas.css'
})
export class Videoaulas implements OnInit {

  aulas: VideoAula[] = [];
  carregando = true;
  erro = '';

  private apiUrl = 'https://localhost:7158/api/VideoAulas';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.carregarVideoaulas();
  }

  carregarVideoaulas(): void {
    this.http.get<VideoAula[]>(this.apiUrl).subscribe({
      next: (resposta) => {
        this.aulas = resposta;
        this.carregando = false;
      },
      error: (erro) => {
        console.error(erro);
        this.erro = 'Não foi possível carregar as videoaulas.';
        this.carregando = false;
      }
    });
  }

  obterUrlVideo(url: string): string {
    if (url.startsWith('http')) {
      return url;
    }

    return `https://localhost:7158${url}`;
  }
}
