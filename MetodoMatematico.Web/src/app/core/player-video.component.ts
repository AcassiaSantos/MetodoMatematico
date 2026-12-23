import { Component, computed, inject, input, linkedSignal } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { identificarVideo } from './video';

/** Reproduz uma videoaula enviada por arquivo, link direto ou YouTube. */
@Component({
  selector: 'app-player-video',
  standalone: true,
  templateUrl: './player-video.component.html',
  styleUrl: './player-video.component.css'
})
export class PlayerVideo {
  url = input.required<string>();
  titulo = input('Videoaula');

  video = computed(() => identificarVideo(this.url()));

  /** Volta a false sempre que o endereço muda. */
  falhou = linkedSignal({ source: this.url, computation: () => false });

  // Seguro: o endereço é montado aqui, só com o identificador já validado.
  incorporado = computed(() => {
    const video = this.video();
    return video?.tipo === 'youtube'
      ? this.sanitizer.bypassSecurityTrustResourceUrl(`https://www.youtube-nocookie.com/embed/${video.id}`)
      : null;
  });

  private sanitizer = inject(DomSanitizer);
}
