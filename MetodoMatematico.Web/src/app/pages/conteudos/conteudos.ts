import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { dataHora, mensagemErro } from '../../core/formato';

interface Conteudo {
  id: number;
  titulo: string;
  texto: string;
  materia: string | null;
  assunto: string | null;
  dataPublicacao: string;
  nomeMonitor: string;
}

@Component({
  selector: 'app-conteudos',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './conteudos.html',
  styleUrls: ['./conteudos.css', '../comum.css']
})
export class Conteudos implements OnInit {
  busca = signal('');
  conteudos = signal<Conteudo[]>([]);
  carregando = signal(true);
  erro = signal('');

  filtrados = computed(() => {
    const termo = this.busca().toLowerCase().trim();

    return this.conteudos().filter(c =>
      [c.titulo, c.texto, c.materia, c.assunto, c.nomeMonitor]
        .some(campo => campo?.toLowerCase().includes(termo))
    );
  });

  dataHora = dataHora;

  private http = inject(HttpClient);

  ngOnInit(): void {
    this.carregar();
  }

  async carregar(): Promise<void> {
    this.carregando.set(true);
    this.erro.set('');
    try {
      this.conteudos.set(await firstValueFrom(this.http.get<Conteudo[]>(apiUrl('/Conteudos'))));
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar os conteúdos.'));
    } finally {
      this.carregando.set(false);
    }
  }
}
