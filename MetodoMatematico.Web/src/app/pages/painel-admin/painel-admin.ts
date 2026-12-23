import { Component, OnInit, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, firstValueFrom, forkJoin } from 'rxjs';
import { apiUrl } from '../../core/api.config';
import { Avisos } from '../../core/avisos';
import { dataHora, mensagemErro } from '../../core/formato';
import { identificarVideo } from '../../core/video';

type Tipo = 'alunos' | 'monitores';
type TipoPublicacao = 'conteudos' | 'videoaulas' | 'simulados';

interface Publicacao {
  id: number;
  titulo: string;
  materia: string | null;
  assunto?: string | null;
  texto?: string;
  descricao?: string | null;
  urlVideo?: string;
  tempoMinutos?: number;
  dataPublicacao?: string;
  dataCriacao?: string;
  publicado: boolean;
  nomeMonitor: string | null;
}

interface Usuario {
  id: number;
  nome: string;
  email: string;
  celular?: string;
  ativo: boolean;
  dataCadastro: string;
  motivoSuspensao: string | null;
  dataAlteracaoStatus: string | null;
}

// Mesmo texto gravado pela API na exclusão lógica (AdminController).
const MOTIVO_EXCLUSAO = 'Perfil excluído pelo administrador.';

@Component({
  selector: 'app-painel-admin',
  standalone: true,
  templateUrl: './painel-admin.html',
  styleUrl: './painel-admin.css'
})
export class PainelAdmin implements OnInit {
  administradorNome = localStorage.getItem('adminNome') || 'Administrador';

  carregando = signal(true);
  processando = signal(false);
  erro = signal('');

  alunos = signal<Usuario[]>([]);
  monitores = signal<Usuario[]>([]);
  publicacoes = signal<Record<TipoPublicacao, Publicacao[]>>({ conteudos: [], videoaulas: [], simulados: [] });
  duvidas = signal<{ respondida: boolean }[]>([]);

  gruposPublicacoes = computed(() => [
    { tipo: 'conteudos' as TipoPublicacao, titulo: 'Conteúdos', itens: this.publicacoes().conteudos },
    { tipo: 'videoaulas' as TipoPublicacao, titulo: 'Videoaulas', itens: this.publicacoes().videoaulas },
    { tipo: 'simulados' as TipoPublicacao, titulo: 'Simulados', itens: this.publicacoes().simulados }
  ]);

  plataforma = computed(() => [
    ...this.gruposPublicacoes().map(g => ({
      nome: g.titulo,
      total: g.itens.length,
      detalhe: `${g.itens.filter(i => i.publicado).length} no ar`
    })),
    {
      nome: 'Dúvidas',
      total: this.duvidas().length,
      detalhe: `${this.duvidas().filter(d => !d.respondida).length} sem resposta`
    }
  ]);

  data = dataHora;
  identificarVideo = identificarVideo;

  grupos = computed(() => [
    { tipo: 'alunos' as Tipo, titulo: 'Gerenciamento de alunos', singular: 'aluno', usuarios: this.alunos() },
    { tipo: 'monitores' as Tipo, titulo: 'Gerenciamento de monitores', singular: 'monitor', usuarios: this.monitores() }
  ]);

  inativos = computed(() =>
    this.grupos().flatMap(g =>
      g.usuarios
        .filter(u => !u.ativo)
        .map(usuario => ({ tipo: g.tipo, singular: g.singular, usuario }))
    )
  );

  suspensos = computed(() =>
    this.inativos().filter(i => this.situacao(i.usuario) === 'Suspenso').length
  );

  constructor(
    private http: HttpClient,
    private router: Router,
    private avisos: Avisos
  ) {}

  ngOnInit(): void {
    this.carregar();
  }

  async carregar(): Promise<void> {
    const listar = <T>(rota: string) => this.http.get<T[]>(apiUrl(rota));

    this.erro.set('');
    try {
      const r = await firstValueFrom(forkJoin({
        alunos: listar<Usuario>('/Admin/alunos'),
        monitores: listar<Usuario>('/Admin/monitores'),
        conteudos: listar<Publicacao>('/Admin/conteudos'),
        videoaulas: listar<Publicacao>('/Admin/videoaulas'),
        simulados: listar<Publicacao>('/Admin/simulados'),
        duvidas: listar<{ respondida: boolean }>('/Duvidas')
      }));

      this.alunos.set(r.alunos);
      this.monitores.set(r.monitores);
      this.publicacoes.set({ conteudos: r.conteudos, videoaulas: r.videoaulas, simulados: r.simulados });
      this.duvidas.set(r.duvidas);
    } catch (erro) {
      this.erro.set(mensagemErro(erro, 'Não foi possível carregar as informações do painel.'));
    } finally {
      this.carregando.set(false);
    }
  }

  async suspender(tipo: Tipo, usuario: Usuario): Promise<void> {
    const motivo = await this.avisos.pedirTexto({
      titulo: 'Suspender perfil',
      texto: `${usuario.nome} perderá o acesso à plataforma até ser reativado.`,
      campo: 'Motivo da suspensão',
      acao: 'Suspender',
      perigo: true
    });
    if (!motivo) return;

    await this.executar(this.http.put(apiUrl(`/Admin/${tipo}/${usuario.id}/suspender`), { motivo }));
  }

  async reativar(tipo: Tipo, usuario: Usuario): Promise<void> {
    if (!(await this.avisos.confirmar({
      titulo: 'Reativar perfil',
      texto: `${usuario.nome} voltará a ter acesso à plataforma.`,
      acao: 'Reativar'
    }))) return;

    await this.executar(this.http.put(apiUrl(`/Admin/${tipo}/${usuario.id}/reativar`), {}));
  }

  async excluir(tipo: Tipo, usuario: Usuario): Promise<void> {
    if (!(await this.avisos.confirmar({
      titulo: 'Excluir perfil',
      texto: `O acesso de ${usuario.nome} será bloqueado, mas os dados serão mantidos.`,
      acao: 'Excluir',
      perigo: true
    }))) return;

    await this.executar(this.http.delete(apiUrl(`/Admin/${tipo}/${usuario.id}`)));
  }

  async moderar(tipo: TipoPublicacao, item: Publicacao): Promise<void> {
    const publicado = !item.publicado;

    if (!(await this.avisos.confirmar({
      titulo: publicado ? 'Republicar' : 'Ocultar publicação',
      texto: publicado
        ? `"${item.titulo}" voltará a aparecer para os alunos.`
        : `"${item.titulo}" deixará de aparecer para os alunos. Os dados serão mantidos.`,
      acao: publicado ? 'Republicar' : 'Ocultar',
      perigo: !publicado
    }))) return;

    await this.executar(this.http.put(apiUrl(`/Admin/${tipo}/${item.id}/publicacao`), { publicado }));
  }

  situacao(usuario: Usuario): 'Ativo' | 'Suspenso' | 'Excluído' {
    if (usuario.ativo) return 'Ativo';
    return usuario.motivoSuspensao === MOTIVO_EXCLUSAO ? 'Excluído' : 'Suspenso';
  }

  irPara(id: string): void {
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' });
  }

  sair(): void {
    localStorage.clear();
    this.router.navigate(['/']);
  }

  private async executar(chamada: Observable<object>): Promise<void> {
    if (this.processando()) return;

    this.processando.set(true);
    try {
      const resposta = await firstValueFrom(chamada) as { mensagem?: string };
      this.avisos.sucesso(resposta.mensagem ?? 'Alteração concluída.');
      await this.carregar();
    } catch (erro) {
      this.avisos.erro(mensagemErro(erro));
    } finally {
      this.processando.set(false);
    }
  }
}
