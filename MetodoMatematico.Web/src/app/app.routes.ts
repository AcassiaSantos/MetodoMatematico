
import { Routes } from '@angular/router';

import { InicioRoute } from './pages/inicio-route';
import { Entrar } from './pages/entrar/entrar';
import { exigirPerfil } from './core/sessao';
import { CadastroAluno } from './pages/cadastro-aluno/cadastro-aluno';
import { CadastroMonitor } from './pages/cadastro-monitor/cadastro-monitor';
import { PainelAluno } from './pages/painel-aluno/painel-aluno';
import { PainelMonitor } from './pages/painel-monitor/painel-monitor';
import { PainelAdmin } from './pages/painel-admin/painel-admin';

import { Conteudos } from './pages/conteudos/conteudos';
import { Videoaulas } from './pages/videoaulas/videoaulas';
import { Simulados } from './pages/simulados/simulados';
import { Duvidas } from './pages/duvidas/duvidas';
import { Jogos } from './pages/jogos/jogos';

import { PublicarConteudo } from './pages/publicar-conteudo/publicar-conteudo';
import { PublicarVideoaula } from './pages/publicar-videoaula/publicar-videoaula';
import { CriarSimulado } from './pages/criar-simulado/criar-simulado';
import { ResponderDuvidas } from './pages/responder-duvidas/responder-duvidas';

export const routes: Routes = [
  { path: '', component: InicioRoute, pathMatch: 'full' },

  { path: 'entrar', component: Entrar },
  { path: 'login-aluno', redirectTo: 'entrar' },
  { path: 'cadastro-aluno', component: CadastroAluno },
  { path: 'login-monitor', redirectTo: 'entrar' },
  { path: 'cadastro-monitor', component: CadastroMonitor },

  { path: 'painel-aluno', component: PainelAluno, canActivate: [exigirPerfil('Aluno')] },
  { path: 'painel-monitor', component: PainelMonitor, canActivate: [exigirPerfil('Monitor')] },
  { path: 'painel-admin', component: PainelAdmin, canActivate: [exigirPerfil('Administrador')] },

  { path: 'conteudos', component: Conteudos, canActivate: [exigirPerfil('Aluno')] },
  { path: 'videoaulas', component: Videoaulas, canActivate: [exigirPerfil('Aluno')] },
  { path: 'simulados', component: Simulados, canActivate: [exigirPerfil('Aluno')] },
  { path: 'duvidas', component: Duvidas, canActivate: [exigirPerfil('Aluno')] },
  { path: 'jogos', component: Jogos, canActivate: [exigirPerfil('Aluno')] },

  { path: 'publicar-conteudo', component: PublicarConteudo, canActivate: [exigirPerfil('Monitor')] },
  { path: 'publicar-videoaula', component: PublicarVideoaula, canActivate: [exigirPerfil('Monitor')] },
  { path: 'criar-simulado', component: CriarSimulado, canActivate: [exigirPerfil('Monitor')] },
  { path: 'responder-duvidas', component: ResponderDuvidas, canActivate: [exigirPerfil('Monitor')] },

  { path: '**', redirectTo: '' }
];
