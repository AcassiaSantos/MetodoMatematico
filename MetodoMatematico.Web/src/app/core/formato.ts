import { HttpErrorResponse } from '@angular/common/http';

/** Mensagem de erro da API, pronta para exibir ao usuário. */
export function mensagemErro(erro: unknown, padrao = 'Não foi possível concluir a operação.'): string {
  if (!(erro instanceof HttpErrorResponse)) return padrao;
  if (erro.status === 0) return 'Não foi possível conectar à API. Verifique se ela está em execução.';
  if (erro.status === 413) return 'O arquivo é maior do que o permitido.';
  return erro.error?.mensagem || padrao;
}

/** Data e hora local. A API grava em UTC, sem o indicador de fuso horário. */
export function dataHora(valor: string | null | undefined): string {
  if (!valor) return '—';
  return new Date(/Z|[+-]\d\d:\d\d$/.test(valor) ? valor : valor + 'Z')
    .toLocaleString('pt-BR', { dateStyle: 'short', timeStyle: 'short' });
}

/** Segundos no formato mm:ss. */
export function duracao(segundos: number): string {
  const s = Math.max(0, Math.round(segundos));
  return `${String(Math.floor(s / 60)).padStart(2, '0')}:${String(s % 60).padStart(2, '0')}`;
}
