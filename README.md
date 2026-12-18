# Método Matemático

**Aprenda. Pratique. Evolua.**



Plataforma educacional que auxilia estudantes no aprendizado da matemática por meio de conteúdos escritos, videoaulas, simulados, esclarecimento de dúvidas e jogos educativos.

## Sumário

- Funcionalidades
- Tecnologias
- Como executar o projeto
- Documentação da API
- Segurança
- Status do projeto

## Funcionalidades

A plataforma possui três perfis de acesso: **Aluno**, **Monitor** e **Administrador**.

### Aluno

- Cadastro e login
- Acesso a conteúdos escritos e videoaulas
- Participação em simulados
- Envio de dúvidas aos monitores
- Jogos educativos
- Histórico de resultados

### Monitor

- Cadastro e login
- Publicação de conteúdos escritos
- Cadastro de videoaulas
- Criação de simulados e questões
- Resposta às dúvidas dos alunos

### Administrador

- Login administrativo
- Listagem de alunos e monitores
- Suspensão e reativação de perfis
- Exclusão lógica de perfis
- Controle administrativo de usuários

## Tecnologias

| Categoria                  | Tecnologia                     |
| -------------------------- | ------------------------------ |
| Linguagem                  | C#                             |
| Framework                  | .NET 10 e ASP.NET Core Web API |
| ORM                        | Entity Framework Core          |
| Banco de dados             | MySQL                          |
| Autenticação e autorização | JWT                            |
| Documentação               | Swagger / OpenAPI              |
| Ferramentas                | Visual Studio, Git e GitHub    |

## Como executar o projeto

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MySQL](https://dev.mysql.com/downloads/)
- [Git](https://git-scm.com/)
- Ferramenta de linha de comando do Entity Framework Core:

bash
```bash
dotnet tool install --global dotnet-ef
```

### Passo a passo

1. Clone o repositório e acesse a pasta do projeto da API:&#x20;

   bash
   ```bash
   git clone <url-do-repositorio>
   cd <pasta-do-projeto>
   ```
2. Configure a conexão com o banco de dados MySQL.
3. Configure as variáveis e os segredos necessários para a autenticação JWT e a criação do administrador. Não envie esses valores para o repositório.
4. Restaure as dependências:&#x20;

   bash
   ```bash
   dotnet restore
   ```
5. Aplique as migrations para criar as tabelas:&#x20;

   bash
   ```bash
   dotnet ef database update
   ```
6. Execute a API:&#x20;

   bash
   ```bash
   dotnet run --launch-profile https
   ```

Se preferir, abra a solução no Visual Studio e execute o projeto por lá.

## Documentação da API

Com o projeto em execução, os endpoints podem ser consultados e testados pelo Swagger:



`https://localhost:7158/swagger`

### Principais grupos de endpoints

| Grupo        | Funcionalidade                         |
| ------------ | -------------------------------------- |
| `Auth`       | Cadastro e login de alunos e monitores |
| `AdminAuth`  | Login do administrador                 |
| `Admin`      | Gerenciamento de usuários              |
| `Conteudos`  | Gerenciamento de conteúdos escritos    |
| `VideoAulas` | Gerenciamento de videoaulas            |
| `Simulados`  | Simulados, questões e correção         |
| `Duvidas`    | Perguntas e respostas                  |
| `Jogos`      | Registro e histórico de resultados     |

## Segurança

- Autenticação com JWT
- Autorização conforme o perfil do usuário
- Proteção de rotas
- Armazenamento de senhas em formato de hash
- Consentimento dos termos de uso e da LGPD no cadastro

## Status do projeto

A versão local da API foi desenvolvida e suas principais funcionalidades foram validadas.



A configuração do ambiente de produção e a implantação em nuvem serão documentadas após sua conclusão.