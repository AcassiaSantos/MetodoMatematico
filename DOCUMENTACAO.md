# Documentação do Sistema: Método Matemático

**Versão:** 1.0
**Desenvolvedora:** Acassia Santos
**Repositório:** https://github.com/AcassiaSantos/MetodoMatematico

## 1. Apresentação

O Método Matemático é uma plataforma educacional que auxilia estudantes no aprendizado da matemática por meio de conteúdos escritos, videoaulas, simulados, esclarecimento de dúvidas e jogos educativos. A plataforma aproxima alunos e monitores em um ambiente digital de estudo, prática e acompanhamento.

## 2. Objetivo

Desenvolver um sistema web que facilite o ensino e a aprendizagem da matemática, permitindo que alunos acessem materiais e pratiquem seus conhecimentos, enquanto monitores compartilham conteúdos e auxiliam os estudantes.

## 3. Funcionalidades por perfil

**Aluno**
- Cadastro e autenticação
- Consulta de conteúdos escritos e videoaulas
- Realização de simulados
- Envio de dúvidas aos monitores
- Participação em jogos educativos
- Consulta de resultados e histórico

**Monitor**
- Cadastro e autenticação
- Publicação de conteúdos escritos e videoaulas
- Criação de simulados, questões e alternativas
- Consulta e resposta às dúvidas

**Administrador (acesso restrito)**
- Listagem de alunos e monitores
- Suspensão e reativação de contas
- Exclusão lógica de perfis
- Registro do motivo e da data das alterações de status

## 4. Regras de negócio

- Rotas protegidas exigem um token JWT válido.
- Cada perfil acessa apenas as funcionalidades permitidas a ele.
- Somente monitores publicam materiais, criam simulados e respondem dúvidas.
- Não há cadastro público de administrador.
- A correção dos simulados é automática, conforme as alternativas corretas cadastradas.
- Somente administradores suspendem e reativam usuários.
- A suspensão registra o motivo e a data da alteração.
- As senhas são armazenadas com hash.

## 5. Tecnologias

- **Back-end:** C#, ASP.NET Core Web API, Entity Framework Core, MySQL, JWT e Swagger.
- **Front-end:** Angular, TypeScript, HTML e CSS.

## 6. Arquitetura

O front-end e o back-end estão no mesmo repositório.

- **MetodoMatematico.API:** regras de negócio, autenticação, autorização, requisições HTTP e comunicação com o banco.
- **MetodoMatematico.Web:** interface, telas de cadastro e login, painéis e apresentação dos conteúdos.

## 7. Banco de dados

MySQL, acessado pelo Entity Framework Core, que mapeia as entidades e aplica as migrações.

| Entidade | Descrição |
|---|---|
| Alunos | Dados dos estudantes |
| Monitores | Dados dos monitores |
| Administradores | Dados administrativos |
| Conteudos | Materiais escritos |
| VideoAulas | Dados das videoaulas |
| Simulados | Avaliações |
| Questoes | Perguntas dos simulados |
| Alternativas | Opções das questões |
| TentativasSimulado | Tentativas dos alunos |
| Duvidas | Dúvidas dos estudantes |

## 8. Endpoints da API

### 8.1 Autenticação (AuthController)

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Auth/cadastro-aluno` | Cadastra um aluno |
| POST | `/api/Auth/cadastro-monitor` | Cadastra um monitor |
| POST | `/api/Auth/login` | Login geral: identifica o perfil e devolve as contas em que a senha confere |
| POST | `/api/Auth/login-aluno` | Autentica um aluno |
| POST | `/api/Auth/login-monitor` | Autentica um monitor |
| POST | `/api/Auth/login-administrador` | Autentica um administrador |

No cadastro, a senha é armazenada com hash. No login, a API valida as credenciais e retorna os dados do usuário e um token JWT.

**Administrador:** a conta inicial é criada a partir das configurações privadas `Admin:Email`, `Admin:Nome` e `Admin:Senha`. O acesso usa o perfil `Administrador`, com JWT.

### 8.2 Conteúdos (ConteudosController)

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Conteudos` | Publica um conteúdo |
| GET | `/api/Conteudos` | Lista os conteúdos |
| GET | `/api/Conteudos/{id}` | Consulta um conteúdo |
| GET | `/api/Conteudos/minhas` | Lista os conteúdos do monitor autenticado |
| PUT | `/api/Conteudos/{id}` | Edita um conteúdo próprio |
| DELETE | `/api/Conteudos/{id}` | Oculta um conteúdo próprio, sem apagar os dados |

### 8.3 Videoaulas (VideoAulasController)

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/VideoAulas` | Publica uma videoaula (`multipart/form-data`) |
| GET | `/api/VideoAulas` | Lista as videoaulas |
| GET | `/api/VideoAulas/{id}` | Consulta uma videoaula |
| GET | `/api/VideoAulas/minhas` | Lista as videoaulas do monitor autenticado |
| PUT | `/api/VideoAulas/{id}` | Edita título, matéria e assunto de uma videoaula própria |
| DELETE | `/api/VideoAulas/{id}` | Oculta uma videoaula própria, sem apagar os dados |

Na publicação, informe `ArquivoVideo` (MP4, WEBM, MOV ou AVI, até 500 MB) ou `UrlVideo`, nunca os dois. O link deve ser de um vídeo do YouTube ou um endereço HTTPS terminado em MP4, M4V, WEBM ou OGV.

### 8.4 Simulados, questões e correção (SimuladosController)

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Simulados` | Cria um simulado |
| GET | `/api/Simulados` | Lista os simulados |
| GET | `/api/Simulados/{id}` | Consulta um simulado |
| GET | `/api/Simulados/meus` | Lista os simulados do monitor autenticado |
| PUT | `/api/Simulados/{id}` | Edita um simulado próprio |
| DELETE | `/api/Simulados/{id}` | Oculta um simulado próprio, sem apagar os dados |
| GET | `/api/Simulados/historico` | Lista as tentativas do aluno autenticado |
| POST | `/api/Simulados/questoes` | Adiciona questões e alternativas |
| POST | `/api/Simulados/corrigir` | Corrige as respostas e registra o resultado |

### 8.5 Dúvidas (DuvidasController)

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Duvidas` | Registra uma dúvida |
| GET | `/api/Duvidas` | Consulta as dúvidas (monitor e administrador) |
| GET | `/api/Duvidas/minhas` | Lista as dúvidas e respostas do aluno autenticado |
| POST | `/api/Duvidas/{id}/respostas` | Responde uma dúvida (monitor) |

Na correção, o `CorrecaoSimuladoService` identifica o aluno pelo token, valida as respostas, calcula acertos, erros e pontuação e registra a tentativa. O `QuestaoService` gerencia as questões.

### 8.6 Jogos (JogoService)

Processa e registra a pontuação e o nível obtidos nos jogos educativos.

### 8.7 Administração (AdminController)

Acesso exclusivo: `[Authorize(Roles = "Administrador")]`.

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Admin/alunos` | Lista os alunos |
| GET | `/api/Admin/monitores` | Lista os monitores |
| PUT | `/api/Admin/alunos/{id}/suspender` | Suspender um aluno |
| PUT | `/api/Admin/alunos/{id}/reativar` | Reativar um aluno |
| PUT | `/api/Admin/monitores/{id}/suspender` | Suspender um monitor |
| PUT | `/api/Admin/monitores/{id}/reativar` | Reativar um monitor |
| DELETE | `/api/Admin/alunos/{id}` | Exclusão lógica de um aluno |
| DELETE | `/api/Admin/monitores/{id}` | Exclusão lógica de um monitor |
| GET | `/api/Admin/{tipo}` | Lista `conteudos`, `videoaulas` ou `simulados`, inclusive ocultos |
| PUT | `/api/Admin/{tipo}/{id}/publicacao` | Oculta ou republica o item |

## 9. Autenticação e autorização

Após o login, o token deve ser enviado nas requisições protegidas:

`Authorization: Bearer {token}`

| Situação | Resultado |
|---|---|
| Sem token em rota protegida | HTTP 401 |
| Perfil sem permissão | HTTP 403 |
| Token válido e perfil autorizado | Acesso permitido |

## 10. Testes realizados (Swagger)

| Fluxo | O que foi testado |
|---|---|
| Autenticação | Cadastro e login de aluno e monitor, uso do token e controle por perfil |
| Conteúdos e videoaulas | Publicação e consulta |
| Simulados | Cadastro, questões, tentativa e correção (tentativa ID 3: 2 acertos, 0 erros, 100 pontos) |
| Dúvidas | Envio e resposta |
| Jogos | Registro de resultado (100 pontos, nível Fácil) |
| Administração | Funcionalidades de listagem, suspensão e reativação implementadas |

## 11. Códigos de resposta HTTP

| Código | Significado |
|---|---|
| 200 | Sucesso |
| 201 | Registro criado |
| 400 | Dados inválidos |
| 401 | Não autenticado |
| 403 | Sem permissão |
| 404 | Não encontrado |
| 500 | Erro interno |

## 12. Instalação e execução

**Requisitos:** .NET SDK 10, Node.js, Angular CLI, MySQL Server e Visual Studio ou VS Code.

```bash
git clone https://github.com/AcassiaSantos/MetodoMatematico.git
cd MetodoMatematico
```

Configure a conexão com o MySQL, o JWT e o administrador inicial com User Secrets ou variáveis de ambiente. Não publique senhas no repositório. O arquivo `appsettings.Example.json` mostra apenas o formato das chaves.

**API:** no Visual Studio, execute `Update-Database` no Console do Gerenciador de Pacotes e inicie a aplicação. Pelo terminal:

```bash
cd MetodoMatematico.API
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile https
```

Swagger: `https://localhost:7158/swagger`

**Front-end:** em outro terminal, na raiz do repositório:

```bash
cd MetodoMatematico.Web
npm install
ng serve
```

Acesse `http://localhost:4200`.

## 13. Implantação em produção

Nesta versão, o sistema é executado em ambiente local, com MySQL local. A publicação em nuvem está pendente.

Configurações necessárias (somente os nomes): `ConnectionStrings:DefaultConnection`, `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `Admin:Email`, `Admin:Nome` e `Admin:Senha`.

## 14. Considerações finais

O Método Matemático integra ensino, avaliação e comunicação em uma plataforma educacional. A separação entre Angular, ASP.NET Core Web API e MySQL organiza a aplicação em camadas, e a autenticação JWT com controle de perfis protege os recursos.

**Método Matemático: Aprenda. Pratique. Evolua.**
