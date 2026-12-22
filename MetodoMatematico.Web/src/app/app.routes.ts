
import { Routes } from '@angular/router';

import { InicioRoute } from './pages/inicio-route';
import { LoginAluno } from './pages/login-aluno/login-aluno';
import { CadastroAluno } from './pages/cadastro-aluno/cadastro-aluno';
import { LoginMonitor } from './pages/login-monitor/login-monitor';
import { LoginAdmin } from './pages/login-admin/login-admin';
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

  { path: 'login-aluno', component: LoginAluno },
  { path: 'cadastro-aluno', component: CadastroAluno },
  { path: 'login-monitor', component: LoginMonitor },
  { path: 'login-admin', component: LoginAdmin },
  { path: 'cadastro-monitor', component: CadastroMonitor },

  { path: 'painel-aluno', component: PainelAluno },
  { path: 'painel-monitor', component: PainelMonitor },
  { path: 'painel-admin', component: PainelAdmin },

  { path: 'conteudos', component: Conteudos },
  { path: 'videoaulas', component: Videoaulas },
  { path: 'simulados', component: Simulados },
  { path: 'duvidas', component: Duvidas },
  { path: 'jogos', component: Jogos },

  { path: 'publicar-conteudo', component: PublicarConteudo },
  { path: 'publicar-videoaula', component: PublicarVideoaula },
  { path: 'criar-simulado', component: CriarSimulado },
  { path: 'responder-duvidas', component: ResponderDuvidas },

  { path: '**', redirectTo: '' }
];

