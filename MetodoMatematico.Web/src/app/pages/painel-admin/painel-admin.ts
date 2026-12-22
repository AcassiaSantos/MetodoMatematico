
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { forkJoin, Observable } from 'rxjs';

interface UsuarioAdmin {
  id: number;
  nome: string;
  email: string;
  celular?: string;
  ativo: boolean;
  dataCadastro?: string;
  motivoSuspensao?: string | null;
  dataAlteracaoStatus?: string | null;
}

@Component({
  selector: 'app-painel-admin',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './painel-admin.html',
  styleUrl: './painel-admin.css'
})
export class PainelAdmin implements OnInit {

  private readonly api = '/api/Admin';

  administradorNome = 'Administrador';

  alunos: UsuarioAdmin[] = [];
  monitores: UsuarioAdmin[] = [];

  carregando = false;
  mensagem = '';
  erro = '';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.administradorNome =
      localStorage.getItem('adminNome') ||
      'Administrador';

    this.carregarDados();
  }

  get totalSuspensos(): number {
    const alunosSuspensos = this.alunos.filter(aluno => !aluno.ativo).length;
    const monitoresSuspensos = this.monitores.filter(monitor => !monitor.ativo).length;

    return alunosSuspensos + monitoresSuspensos;
  }

  private obterHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('token');

    if (!token) {
      this.erro = 'Não existe token de autenticação. Entre novamente.';
      return null;
    }

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  carregarDados(): void {
    const headers = this.obterHeaders();

    if (!headers) {
      return;
    }

    this.carregando = true;
    this.erro = '';

    forkJoin({
      alunos: this.http.get<UsuarioAdmin[]>(
        `${this.api}/alunos`,
        { headers }
      ),

      monitores: this.http.get<UsuarioAdmin[]>(
        `${this.api}/monitores`,
        { headers }
      )
    }).subscribe({
      next: (resposta) => {
        this.alunos = resposta.alunos ?? [];
        this.monitores = resposta.monitores ?? [];

        this.carregando = false;
      },

      error: (erro: HttpErrorResponse) => {
        this.carregando = false;
        this.tratarErro(erro);
      }
    });
  }

  // NAVEGAÇÃO INTERNA DO PAINEL
  irPara(secao: string): void {
    const elemento = document.getElementById(secao);

    elemento?.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });
  }

  suspenderAluno(aluno: UsuarioAdmin): void {
    this.suspender('alunos', aluno, 'aluno');
  }

  suspenderMonitor(monitor: UsuarioAdmin): void {
    this.suspender('monitores', monitor, 'monitor');
  }

  private suspender(
    tipo: 'alunos' | 'monitores',
    usuario: UsuarioAdmin,
    descricao: string
  ): void {
    const motivo = prompt(
      `Informe o motivo da suspensão do ${descricao} ${usuario.nome}:`
    );

    if (motivo === null) {
      return;
    }

    if (!motivo.trim()) {
      alert('Informe um motivo para a suspensão.');
      return;
    }

    const headers = this.obterHeaders();

    if (!headers) {
      return;
    }

    const requisicao = this.http.put(
      `${this.api}/${tipo}/${usuario.id}/suspender`,
      { motivo: motivo.trim() },
      { headers }
    );

    this.executarAcao(
      requisicao,
      `${descricao} suspenso com sucesso!`
    );
  }

  reativarAluno(aluno: UsuarioAdmin): void {
    this.reativar('alunos', aluno, 'aluno');
  }

  reativarMonitor(monitor: UsuarioAdmin): void {
    this.reativar('monitores', monitor, 'monitor');
  }

  private reativar(
    tipo: 'alunos' | 'monitores',
    usuario: UsuarioAdmin,
    descricao: string
  ): void {
    const headers = this.obterHeaders();

    if (!headers) {
      return;
    }

    const requisicao = this.http.put(
      `${this.api}/${tipo}/${usuario.id}/reativar`,
      {},
      { headers }
    );

    this.executarAcao(
      requisicao,
      `${descricao} reativado com sucesso!`
    );
  }

  excluirAluno(aluno: UsuarioAdmin): void {
    this.excluir('alunos', aluno, 'aluno');
  }

  excluirMonitor(monitor: UsuarioAdmin): void {
    this.excluir('monitores', monitor, 'monitor');
  }

  private excluir(
    tipo: 'alunos' | 'monitores',
    usuario: UsuarioAdmin,
    descricao: string
  ): void {
    const confirmado = confirm(
      `Deseja realmente excluir o perfil de ${usuario.nome}? Esta será uma exclusão lógica.`
    );

    if (!confirmado) {
      return;
    }

    const headers = this.obterHeaders();

    if (!headers) {
      return;
    }

    const requisicao = this.http.delete(
      `${this.api}/${tipo}/${usuario.id}`,
      { headers }
    );

    this.executarAcao(
      requisicao,
      `Perfil do ${descricao} excluído com sucesso!`
    );
  }

  private executarAcao(
    requisicao: Observable<unknown>,
    mensagemSucesso: string
  ): void {
    this.erro = '';
    this.mensagem = '';

    requisicao.subscribe({
      next: () => {
        this.mensagem = mensagemSucesso;
        this.carregarDados();
      },

      error: (erro: HttpErrorResponse) => {
        this.tratarErro(erro);
      }
    });
  }

  private tratarErro(erro: HttpErrorResponse): void {
    if (erro.status === 401) {
      this.erro =
        'A autenticação falhou ou o token expirou. Entre novamente.';
      return;
    }

    if (erro.status === 403) {
      this.erro =
        'Acesso negado. Esta conta não possui perfil de Administrador.';
      return;
    }

    if (erro.status === 0) {
      this.erro =
        'Não foi possível conectar à API. Verifique se ela está em execução na porta 5145.';
      return;
    }

    this.erro =
      erro.error?.mensagem ||
      erro.error?.message ||
      (typeof erro.error === 'string' ? erro.error : null) ||
      'Ocorreu um erro ao executar a operação.';
  }

  sair(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('perfil');
    localStorage.removeItem('adminNome');

    this.router.navigate(['/']);
  }
}
