import { apiAssetUrl } from './api.config';

export type Video =
  | { tipo: 'arquivo'; endereco: string }
  | { tipo: 'link'; endereco: string }
  | { tipo: 'youtube'; endereco: string; id: string };

const HOSTS_YOUTUBE = [
  'youtube.com', 'www.youtube.com', 'm.youtube.com', 'music.youtube.com',
  'youtube-nocookie.com', 'www.youtube-nocookie.com', 'youtu.be'
];

/**
 * Identifica como reproduzir o endereço de uma videoaula. Devolve null se ele
 * não puder ser usado. A API repete e completa esta validação ao cadastrar.
 */
export function identificarVideo(url: string): Video | null {
  if (/^\/videos\/[^/]/.test(url)) return { tipo: 'arquivo', endereco: apiAssetUrl(url) };

  let uri: URL;
  try {
    uri = new URL(url.trim());
  } catch {
    return null;
  }

  if (uri.protocol !== 'https:' || uri.username || uri.password || uri.port) return null;

  if (HOSTS_YOUTUBE.includes(uri.hostname)) {
    const partes = uri.pathname.split('/').filter(Boolean);
    const id = uri.hostname === 'youtu.be'
      ? partes[0]
      : partes.length === 1 && partes[0] === 'watch'
        ? uri.searchParams.get('v')
        : ['embed', 'shorts', 'live'].includes(partes[0]) ? partes[1] : null;

    return id && /^[A-Za-z0-9_-]{11}$/.test(id)
      ? { tipo: 'youtube', id, endereco: `https://www.youtube.com/watch?v=${id}` }
      : null;
  }

  return /\.(mp4|m4v|webm|ogv)$/i.test(uri.pathname) ? { tipo: 'link', endereco: uri.href } : null;
}
