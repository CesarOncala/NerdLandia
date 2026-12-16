# NerdLândia

Rede social para **ranquear, avaliar e montar listas** de filmes, séries, animes e jogos. Os dados vêm das APIs do **TMDb** (filmes e séries) e do **IGDB** (jogos). Projeto da disciplina de Tecnologias Web do curso de Sistemas de Informação da PUC Minas (2º semestre de 2021).

> 🇺🇸 A social web app to **rank, rate and build lists** of movies, TV shows, anime and games, using the **TMDb** and **IGDB** APIs. Built with ASP.NET Core MVC, Entity Framework Core and MySQL for a Web Technologies course at PUC Minas (2021).

## Funcionalidades · Features

- Dashboard com os conteúdos mais bem ranqueados
- Busca e filtro de filmes, séries, animes e jogos
- Página de detalhes com sinopse e trailer
- Avaliação de 1 a 5 estrelas
- Listas e favoritos do usuário
- Comunidade: adicionar amigos e acompanhar as avaliações deles (SignalR)
- Cadastro e login, com senhas protegidas por BCrypt
- Relatórios

## Tecnologias · Tech stack

- **Back-end:** C#, ASP.NET Core MVC (.NET 5), Entity Framework Core 5, Pomelo MySQL, SignalR
- **Front-end:** Razor, AdminLTE 3, jQuery, DataTables
- **Integrações:** TMDb API, IGDB API (autenticação OAuth da Twitch)
- **Arquitetura:** solução em camadas: `Web` (MVC), `Repositorys` (integrações e acesso a dados), `DataAccess` (DbContext e migrations), `Models` e `Enums`

## Como executar · Running locally

Pré-requisitos: [.NET SDK](https://dotnet.microsoft.com/download) e MySQL rodando em `localhost:3306`.

1. Ajuste a connection string `Default` em `NerdLândia/Web/appsettings.json`.
2. Defina as chaves das APIs como variáveis de ambiente (veja `.env.example`):
   ```bash
   export IGDB_CLIENT_ID=...
   export IGDB_CLIENT_SECRET=...
   export TMDB_API_KEY=...
   ```
3. Crie o banco e rode a aplicação:
   ```bash
   cd "NerdLândia"
   dotnet ef database update --project DataAccess --startup-project Web
   dotnet run --project Web
   ```

## Documentação · Documentation

1. [Documentação de Contexto](docs/01-Documentação%20de%20Contexto.md)
2. [Especificação do Projeto](docs/02-Especificação%20do%20Projeto.md)
3. [Metodologia](docs/03-Metodologia.md)
4. [Projeto de Interface](docs/04-Projeto%20de%20Interface.md)
5. [Arquitetura da Solução](docs/05-Arquitetura%20da%20Solução.md)
6. [Template padrão do Site](docs/06-Template%20padrão%20do%20Site.md)
7. [Programação de Funcionalidades](docs/07-Programação%20de%20Funcionalidades.md)
8. [Plano de Testes de Software](docs/08-Plano%20de%20Testes%20de%20Software.md)
9. [Registro de Testes de Software](docs/09-Registro%20de%20Testes%20de%20Software.md)
10. [Plano de Testes de Usabilidade](docs/10-Plano%20de%20Testes%20de%20Usabilidade.md)
11. [Registro de Testes de Usabilidade](docs/11-Registro%20de%20Testes%20de%20Usabilidade.md)
12. [Apresentação do Projeto](docs/12-Apresentação%20do%20Projeto.md)
13. [Referências](docs/13-Referências.md)

## Créditos · Credits

Desenvolvido por **César Henrique Alves Oncala**, com Gabriel Jorge Soalheiro Só, Leonardo Aleixo Lopes, Lucas Fernando Romero, Samuel Santos Moreira e Samara Sathler de Sousa. Orientação: Kleber Jacques Ferreira de Souza.

Originalmente hospedado no GitHub Classroom da PUC Minas · Originally hosted on PUC Minas' GitHub Classroom.
