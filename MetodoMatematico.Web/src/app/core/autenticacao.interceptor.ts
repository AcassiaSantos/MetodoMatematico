import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { apiUrl } from './api.config';
import { Avisos } from './avisos';

/** Envia o token nas chamadas à API e encerra a sessão quando ele deixa de valer. */
export const autenticacao: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('token');

  if (!token || !req.url.startsWith(apiUrl('/')) || req.url.startsWith(apiUrl('/Auth/'))) {
    return next(req);
  }

  const router = inject(Router);
  const avisos = inject(Avisos);

  return next(req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })).pipe(
    catchError((erro: HttpErrorResponse) => {
      // Várias chamadas podem falhar juntas: só a primeira encerra a sessão.
      if (erro.status === 401 && localStorage.getItem('token') === token) {
        localStorage.clear();
        avisos.erro('Sua sessão terminou. Entre novamente.');
        router.navigate(['/entrar']);
      }
      return throwError(() => erro);
    })
  );
};
