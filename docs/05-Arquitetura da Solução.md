# Arquitetura da Solução


## Diagrama de componentes


![Diagrama de componente](https://user-images.githubusercontent.com/52250904/144337804-180ea12d-0111-4f70-963e-73c6f6430708.png)

### Camadas do sistema
![image](https://user-images.githubusercontent.com/52250904/144338354-d91c70e7-15b4-46d1-a1b6-a00729aff684.png)

### Diagrama de implantação

![image](https://user-images.githubusercontent.com/52250904/144338729-6930bf29-12a8-4357-97fa-44f94a05a857.png)




DataAccess: Camada de persistência, responsavel por gerenciar a criação de migrations no banco, é a camada onde fica a classe DataBaseContext, onde são mapeadas as entidades do sistema que são persistidas no banco.

Models: Camada onde são criados os modelos de persistência no banco de dados, como por exemplo o modelo de "Usuario".

Repositorys: Camada onde são criados os repositorys, e a unica que conversa com a  camada de acesso a dados, onde um determinado repositorio é  responsavel pelos serviços pertinentes a um modelo em questão.

Enums: Camada onde ficam os enumeraveis do sistema, estes que são utilizados em dropdowns, status do item da lista e afins.

Web: Camada que possui os controllers e as views do sistema, é onde se tem o layout, os arquivos de estilo e as paginas html.

Entrando mais em detalhes a respeito da camada de persistência:

A camada de persistência foi desenvolvida de modo que apenas ela tem conhecimento das entidades mapeadas no banco de dados, ela basicamente foi feita para o proposito de ser coesa no que se refere realmente por salvar dados no banco, trazer os dados, deleta-los, em suma manipular o banco. A unica camada que pode enchergar a camada de persistencia é a camada de repositorys, onde um determinado repository faz o pedido de alguma atividade no banco a nossa camada de persistência. O framework utilizado na camada de persistência é o ORM Entity Framework Core, com ele pode-se fazer operações como insert, delete, update e create, sem que se faça uso de acesso direto ao banco, além de que na classe DataBaseContext, ele pega os modelos que devem ser persistidos e os cria no banco através das migrations.


## Tecnologias Utilizadas

### Bibliotecas:


BCrypt.Net, para criptografar a senha do usuário.
DataTable, para criar tabelas interativas, com filtros, com paginação e afins.
Toastr, para as notificações do sistema, como exemplo “Item adicionado na lista!”.
SignalR, para criação de chat que funciona em tempo real.
JQuery, já vem como default na instalação do bootstrap e é dependência da biblio-teca DataTable.
Chart.js, para criação dos gráficos de barra e de rosca na tela de relatórios.

### Linguages:

Utilizamos as linguagem de programação C# e Javascript .
Linguagem de marcação Html, e css para criar os estilos.

### IDE utilizada:

Para o desenvolvimento do sistema, utilizamos o Visual Studio Code.

### Framewoks utilizados:

Entity Framework Core
.NET 5 e
Bootstrap 4

O SGBD utilizado foi o MySql Workbench 8.0 CE.


Apresente também uma figura explicando como as tecnologias estão relacionadas ou como uma interação do usuário com o sistema vai ser conduzida, por onde ela passa até retornar uma resposta ao usuário.


## Hospedagem

O sistema foi hospedado no SmarterAsp https://www.smarterasp.net/, configuramos o banco de dados para sincronizar com o MySql e fizemos o deploy da aplicaçõa pela própria plataforma.
