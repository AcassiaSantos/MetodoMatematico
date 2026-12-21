
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-conteudos',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './conteudos.html',
  styleUrl: './conteudos.css'
})
export class Conteudos implements OnInit {

  private apiUrl = 'https://localhost:7158/api/Conteudos';

  busca = '';
  conteudos: any[] = [];
  carregando = false;
  mensagemErro = '';

  assuntos = [
    'Números e operações',
    'Frações',
    'Equações',
    'Geometria',
    'Porcentagem',
    'Matemática financeira'
  ];

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.carregarConteudos();
  }

  carregarConteudos(): void {
    this.carregando = true;
    this.mensagemErro = '';

    this.http.get<any[]>(this.apiUrl).subscribe({
      next: (resposta) => {
        this.conteudos = resposta || [];
        this.carregando = false;
      },
      error: (erro) => {
        console.error('Erro ao carregar conteúdos:', erro);
        this.mensagemErro =
          'Não foi possível carregar os conteúdos. Verifique se a API está funcionando.';
        this.carregando = false;
      }
    });
  }

  get conteudosFiltrados(): any[] {
    if (!this.busca.trim()) {
      return this.conteudos;
    }

    const termo = this.busca.toLowerCase().trim();

    return this.conteudos.filter(conteudo =>
      JSON.stringify(conteudo).toLowerCase().includes(termo)
    );
  }
}
