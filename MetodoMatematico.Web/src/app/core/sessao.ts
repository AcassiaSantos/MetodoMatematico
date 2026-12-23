import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export type Perfil = 'Administrador' | 'Monitor' | 'Aluno';

export interface Conta {
  id: number;
  nome: string;
  email: string;
  perfil: Perfil;
  token: string;
}

const PERFIS: Record<Perfil, { prefixo: string; painel: string }> = {
  Administrador: { prefixo: 'admin', painel: '/painel-admin' },
  Monitor: { prefixo: 'monitor', painel: '/painel-monitor' },
  Aluno: { prefixo: 'aluno', painel: '/painel-aluno' }
};

/** Guarda a sessão e devolve a rota do painel do perfil. */
export function iniciarSessao(conta: Conta): string {
  const { prefixo, painel } = PERFIS[conta.perfil];

  localStorage.clear();
  localStorage.setItem('token', conta.token);
  localStorage.setItem('perfil', conta.perfil);
  localStorage.setItem(`${prefixo}Id`, conta.id.toString());
  localStorage.setItem(`${prefixo}Nome`, conta.nome);
  localStorage.setItem(`${prefixo}Email`, conta.email);

  return painel;
}

function tokenValido(): boolean {
  try {
    const parte = localStorage.getItem('token')!.split('.')[1];
    const dados = JSON.parse(atob(parte.replace(/-/g, '+').replace(/_/g, '/')));
    return dados.exp * 1000 > Date.now();
  } catch {
    return false;
  }
}

/** Libera a rota somente para o perfil informado; a API valida o token em cada chamada. */
export function exigirPerfil(perfil: Perfil): CanActivateFn {
  return () =>
    (localStorage.getItem('perfil') === perfil && tokenValido()) ||
    inject(Router).createUrlTree(['/entrar']);
}
