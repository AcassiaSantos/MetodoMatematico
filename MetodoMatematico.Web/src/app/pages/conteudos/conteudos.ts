
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';

interface ConteudoItem {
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
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './conteudos.html',
  styleUrl: './conteudos.css'
})
export class Conteudos implements OnInit {

  busca = '';
  materiaSelecionada = '';
  assuntoSelecionado = '';

  conteudos: ConteudoItem[] = [];

  carregando = false;
  mensagemErro = '';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.carregarConteudos();
  }

  carregarConteudos(): void {
    this.carregando = true;
    this.mensagemErro = '';

    this.http.get<ConteudoItem[]>('/api/Conteudos').subscribe({
      next: (resposta) => {
        this.conteudos = resposta || [];
        this.carregando = false;
      },
      error: (erro) => {
        console.error('Erro ao carregar conteúdos:', erro);

        this.mensagemErro =
          erro.status === 0
            ? 'Não foi possível conectar à API.'
            : 'Não foi possível carregar os conteúdos.';

        this.carregando = false;
      }
    });
  }

  get materias(): string[] {
    return [...new Set(
      this.conteudos
        .map(c => c.materia)
        .filter((m): m is string => !!m)
    )].sort();
  }

  get assuntos(): string[] {
    return [...new Set(
      this.conteudos
        .filter(c =>
          !this.materiaSelecionada ||
          c.materia === this.materiaSelecionada
        )
        .map(c => c.assunto)
        .filter((a): a is string => !!a)
    )].sort();
  }

  get conteudosFiltrados(): ConteudoItem[] {
    const termo = this.busca.trim().toLowerCase();

    return this.conteudos.filter(conteudo => {
      const correspondeBusca =
        !termo ||
        [
          conteudo.titulo,
          conteudo.texto,
          conteudo.materia || '',
          conteudo.assunto || '',
          conteudo.nomeMonitor
        ].some(valor => valor.toLowerCase().includes(termo));

      const correspondeMateria =
        !this.materiaSelecionada ||
        conteudo.materia === this.materiaSelecionada;

      const correspondeAssunto =
        !this.assuntoSelecionado ||
        conteudo.assunto === this.assuntoSelecionado;

      return correspondeBusca &&
        correspondeMateria &&
        correspondeAssunto;
    });
  }

  limparFiltros(): void {
    this.busca = '';
    this.materiaSelecionada = '';
    this.assuntoSelecionado = '';
  }

  alterarMateria(): void {
    this.assuntoSelecionado = '';
  }
}
