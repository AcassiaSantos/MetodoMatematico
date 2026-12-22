# π Método Matemático

**Aprenda. Pratique. Evolua.**

O Método Matemático é uma plataforma educacional desenvolvida para auxiliar estudantes no aprendizado da matemática por meio de conteúdos escritos, videoaulas, simulados, esclarecimento de dúvidas e jogos educativos.

O projeto busca tornar o aprendizado mais acessível, organizado e interativo, aproximando alunos e monitores em um ambiente digital de ensino.

## Objetivo

Desenvolver uma plataforma que permita aos alunos estudar matemática, praticar seus conhecimentos e acompanhar seu desempenho, enquanto os monitores compartilham materiais e auxiliam no processo de aprendizagem.

## Funcionalidades

### Aluno

- Cadastro e login
- Acesso à área do aluno
- Consulta de conteúdos escritos
- Acesso às videoaulas
- Realização de simulados
- Envio de dúvidas aos monitores
- Participação em jogos educativos
- Acompanhamento do histórico e dos resultados

### Monitor

- Cadastro e login
- Acesso à área do monitor
- Publicação de conteúdos escritos e videoaulas
- Criação de simulados e questões
- Acompanhamento e resposta às dúvidas dos alunos

### Administrador

- Acesso administrativo restrito
- Listagem de alunos e monitores
- Suspensão e reativação de usuários
- Exclusão lógica de perfis
- Controle e gerenciamento da plataforma

## Regras de negócio

- O acesso às áreas do sistema depende de autenticação e do perfil do usuário.
- Apenas monitores publicam conteúdos e videoaulas e criam simulados.
- Alunos enviam dúvidas, e os monitores as respondem.
- Apenas administradores podem suspender, reativar e excluir perfis.
- A exclusão de perfis é lógica: os dados não são apagados fisicamente do banco.
- As senhas são armazenadas somente com hash.

## Tecnologias

| Back-end | Front-end |
| --- | --- |
| C# | Angular |
| ASP.NET Core Web API | TypeScript |
| Entity Framework Core | HTML |
| MySQL | CSS |
| JWT (autenticação e autorização) | |
| Swagger (documentação e testes) | |

## Estrutura do projeto

O front-end e o back-end estão no mesmo repositório:

```text
MetodoMatematico/
├── MetodoMatematico.API/   # Back-end: regras de negócio, autenticação e banco de dados
└── MetodoMatematico.Web/   # Front-end: interface e interação com os usuários
```

## Banco de dados

O sistema utiliza MySQL. Entre as entidades estão: Alunos, Monitores, Administradores, Conteúdos, Videoaulas, Simulados, Questões, Alternativas, Tentativas de simulados e Dúvidas.

## Como executar o projeto

### 1. Requisitos

- .NET SDK 10
- Node.js
- Angular CLI
- MySQL Server
- Visual Studio ou Visual Studio Code

### 2. Clonar o repositório

```bash
git clone https://github.com/AcassiaSantos/MetodoMatematico.git
cd MetodoMatematico
```

### 3. Executar a API (back-end)

Configure a conexão com o MySQL em `MetodoMatematico.API/appsettings.json`, usando suas credenciais locais:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MetodoMatematico;User=SEU_USUARIO;Password=SUA_SENHA"
  }
}
```

**Pelo Visual Studio:** abra o projeto `MetodoMatematico.API`, execute `Update-Database` no Console do Gerenciador de Pacotes e inicie a aplicação.

**Pelo terminal (VS Code):**

```bash
cd MetodoMatematico.API
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile https
```

### 4. Executar o front-end

Com a API em execução, abra **outro terminal** na raiz do repositório:

```bash
cd MetodoMatematico.Web
npm install
ng serve
```

Acesse: `http://localhost:4200`

## Documentação da API

A API possui documentação interativa disponibilizada pelo Swagger, que permite consultar os endpoints, visualizar os parâmetros necessários e testar as requisições HTTP.

Para acessar a documentação, execute o back-end e abra: `https://localhost:7158/swagger`

Os principais módulos da API são:

- Autenticação de alunos e monitores
- Gerenciamento de conteúdos
- Gerenciamento de videoaulas
- Criação e realização de simulados
- Gerenciamento de dúvidas
- Jogos educativos
- Administração de usuários

## Autenticação e segurança

O projeto utiliza autenticação baseada em JWT (JSON Web Token), com controle de acesso conforme o perfil do usuário. As senhas são armazenadas com hash, e as funcionalidades administrativas têm acesso restrito. O sistema também considera o consentimento dos usuários e a proteção de seus dados.

## Desenvolvedora

Projeto desenvolvido por **Acassia Santos**.

Repositório: [GitHub – Método Matemático](https://github.com/AcassiaSantos/MetodoMatematico)

---

**Método Matemático — Aprenda. Pratique. Evolua.**
