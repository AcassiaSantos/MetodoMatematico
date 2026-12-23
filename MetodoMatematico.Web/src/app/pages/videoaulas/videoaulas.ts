import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { dataHora, mensagemErro } from '../../core/formato';
import { PlayerVideo } from '../../core/player-video.component';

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
  imports: [RouterLink, PlayerVideo],
  templateUrl: './videoaulas.html',
  styleUrls: ['../comum.css', './videoaulas.css']
})
export class Videoaulas implements OnInit {
  aulas = signal<VideoAula[]>([]);
  carregando = signal(true);
  erro = signal('');

  dataHora = dataHora;

  private http = inject(HttpClient);

  ngOnInit(): void {
    this.carregar();
  }

  async carregar(): Promise<void> {
    this.carregando.set(true);
    this.erro.set('');
    try {
      this.aulas.set(await firstValueFrom(this.http.get<VideoAula[]>(apiUrl('/VideoAulas'))));
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar as videoaulas.'));
    } finally {
      this.carregando.set(false);
    }
  }
}
