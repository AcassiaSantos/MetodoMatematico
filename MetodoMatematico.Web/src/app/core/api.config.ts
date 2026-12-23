const API_ORIGEM = 'https://localhost:7158';

/** Endereço de uma rota da API. Ex.: apiUrl('/Auth') */
export function apiUrl(caminho: string): string {
  return `${API_ORIGEM}/api${caminho}`;
}

/** Endereço de um arquivo servido pela API. Ex.: apiAssetUrl('/videos/a.mp4') */
export function apiAssetUrl(caminho: string): string {
  return `${API_ORIGEM}${caminho.startsWith('/') ? '' : '/'}${caminho}`;
}
