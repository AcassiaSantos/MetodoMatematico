
import { CommonModule } from '@angular/common';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

interface RespostaItem {
  id: number;
  texto: string;
  dataResposta: string;
  monitorId: number;
  monitor?: {
    id: number;
    nome: string;
  };
}

interface DuvidaItem {
  id: number;
  pergunta: string;
  dataEnvio: string;
  respondida: boolean;
  alunoId: number;
  aluno?: {
    id: number;
    nome: string;
  };
  respostas: RespostaItem[];
}

@Component({
  selector: 'app-responder-duvidas',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './responder-duvidas.html',
  styleUrl: './responder-duvidas.css'
})
export class ResponderDuvidas implements OnInit {

  duvidas: DuvidaItem[] = [];

  respostasDigitadas: Record<number, string> = {};

  carregando = false;
  enviandoId: number | null = null;

  mensagem = '';
  erro = '';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.carregarDuvidas();
  }

  private obterHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('token');
    const perfil = localStorage.getItem('perfil');

    if (!token || perfil !== 'Monitor') {
      this.erro = 'Entre com sua conta de monitor para consultar as dúvidas.';
      return null;
    }

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  carregarDuvidas(): void {
    const headers = this.obterHeaders();

    if (!headers) {
      return;
    }

    this.carregando = true;
    this.erro = '';

    this.http.get<DuvidaItem[]>('/api/Duvidas', { headers }).subscribe({
      next: (resposta) => {
        this.duvidas = (resposta || []).map(duvida => ({
          ...duvida,
          respostas: duvida.respostas || []
        }));

        this.carregando = false;
      },

      error: (erro: HttpErrorResponse) => {
        this.carregando = false;
        this.tratarErro(erro);
      }
    });
  }

  responder(duvida: DuvidaItem): void {
    const texto = this.respostasDigitadas[duvida.id]?.trim();

    this.mensagem = '';
    this.erro = '';

    if (!texto) {
      this.erro = 'Digite sua resposta antes de enviar.';
      return;
    }

    const headers = this.obterHeaders();

    if (!headers) {
      return;
    }

    this.enviandoId = duvida.id;

    this.http.post(
      `/api/Duvidas/${duvida.id}/respostas`,
      { texto },
      { headers }
    ).subscribe({
      next: () => {
        this.mensagem = 'Resposta enviada com sucesso!';
        this.respostasDigitadas[duvida.id] = '';
        this.enviandoId = null;

        this.carregarDuvidas();
      },

      error: (erro: HttpErrorResponse) => {
        this.enviandoId = null;
        this.tratarErro(erro);
      }
    });
  }

  get duvidasPendentes(): number {
    return this.duvidas.filter(d => !d.respondida).length;
  }

  get duvidasRespondidas(): number {
    return this.duvidas.filter(d => d.respondida).length;
  }

  private tratarErro(erro: HttpErrorResponse): void {
    if (erro.status === 401) {
      this.erro = 'Sua sessão expirou. Entre novamente.';
    } else if (erro.status === 403) {
      this.erro = 'Somente monitores podem executar esta operação.';
    } else if (erro.status === 0) {
      this.erro = 'Não foi possível conectar à API.';
    } else {
      this.erro =
        typeof erro.error === 'string'
          ? erro.error
          : erro.error?.mensagem ||
            erro.error?.title ||
            'Ocorreu um erro ao consultar ou responder dúvidas.';
    }
  }
}
