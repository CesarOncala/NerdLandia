# Registro de Testes de Software

## Avaliação

### Validar acessos de acordo com o tipo de usuário

Para validarmos o funcionamento do acesso aos tipos de contas, foi realizado os seguintes testes:
Autenticação com a conta de Usuário
1- Acessamos o site: http://nerdland-001-site1.etempurl.com/


![image](https://user-images.githubusercontent.com/52250904/141699886-f75db43d-3b7a-4670-be9c-20d8b4cc1209.png)

2-  Caso o usuário tenha uma conta, deverá realizar o Login, caso contrário o mesmo terá que criar sua conta clicando em Registre-se. Voltando ao processo de acesso a conta do usuário, o mesmo deverá inserir os dados cadastrados e clicar em Entrar. 


![image](https://user-images.githubusercontent.com/52250904/141699891-345b806c-0799-4656-8c8e-1d7a70732b27.png)



3 – Ao clicar na opção Entrar, o usuário já terá acesso a sua conta e será redirecionado para a Dashboard.

![image](https://user-images.githubusercontent.com/52250904/141699893-b2396b34-b3ff-4678-8afb-c2b725e46f37.png)

 

4 – Podemos perceber que ao lado esquerdo da tela contém um menu com as opções disponíveis para o usuário.

![image](https://user-images.githubusercontent.com/52250904/141699895-e365dbe7-a7f7-4c22-86be-91813eb7a0d4.png)


### Autenticação com a conta de Administrador:

1- Agora iremos entrar com a conta do tipo Administrador. Entre novamente na tela de Login e coloque os dados referentes a conta.


![image](https://user-images.githubusercontent.com/52250904/141699898-bbb33c45-55bb-47d1-80ff-1874b54232b6.png)




2- Ao clicar em entrar, o administrador será redirecionado para a tela de Dashboard.


![image](https://user-images.githubusercontent.com/52250904/141699902-ab21b9c3-7c0c-48b1-b95a-60c1f1816862.png)



3 – Podemos observar que no canto esquerdo da tela, contém os menus, os quais grande parte são iguais aos do tipo conta de usuário, exceto a opção “Usuários”. O administrador também tem acesso aos conteúdos e diferentemente do tipo de conta usuário, ele pode entrar nessa última opção chamada Usuários e realizar diversas ações.




![image](https://user-images.githubusercontent.com/52250904/141699906-7519c6c9-2e62-414e-9ffd-3f4cad4ea8af.png)



4 – Ao clicar em Usuários, temos uma tela a qual o administrador terá acesso a todos as contas cadastradas no site, podendo cadastrar novos usuários, editar, visualizar e excluir contas, além disso pode transformar contas do tipo usuário em contas do tipo administrador.


![image](https://user-images.githubusercontent.com/52250904/141699910-ebd0933e-8647-40c1-915c-589ad0874fd0.png)



Contudo, esse é o processo de testes ao acesso das contas dos dois tipos: administrador e usuário, ambas com suas opções, as quais o administrador possui mais recursos. Os testes foram realizados com sucesso, sem apresentar nenhum erro.
Mudanças já feitas:

 Foram realizadas algumas alterações: antes na conta do tipo usuário, o mesmo tinha no menu uma opção chamada “Usuários” (mesma opção do tipo de conta administrador), quando um usuário tentava acessar essa opção, aparecia uma mensagem de acesso negado como mostra a imagem abaixo, pois essa opção só é permitida ao administrador. Logo ocultamos a opção da conta do tipo usuários.
 
 ![image](https://user-images.githubusercontent.com/52250904/141699920-0294f4b4-6fdc-4317-a237-49341e055b44.png)
 
Mudanças a serem feitas:
Detectamos alguns detalhes que precisamos consertar, como mostrado na imagem abaixo:

                                                   
![image](https://user-images.githubusercontent.com/52250904/141699927-52483352-85d8-4c19-ab18-8cbfcf7806aa.png)

Dependendo do tipo de foto do usuário, algumas ficam bem redimensionadas, outras não, e a questão do nome do usuário que precisa ser alinhado com base no que ele digitou. Portanto são detalhes fáceis de resolver, nossa equipe irá cuidar disso.

### Validar opção de filtro/pesquisa na lista para que possa localizar um conteúdo desejado

Na tela de lista, o usuário tem acesso aos conteúdos que foram adicionados. Neste teste o objetivo é filtrar e pesquisar por itens, para que o usuário não tenha o trabalho de percorrer a lista a todo momento, buscando determinado item.
Para primeiro caso de teste, foi realizado a pesquisa na lista buscando o termo “star wars”
E o resultado foi como desejado, foi apresentado para o usuário apenas os itens pertinentes ao termo digitado, onde foram descartados 4 outros itens não correspondentes. Vale ressaltar que o mesmo resultado foi apresentado, porém com o termo também digitado em UpperCase (tudo maiúsculo).

 ![image](https://user-images.githubusercontent.com/52250904/141699948-d33ce904-35e5-49f5-9efd-760565548983.png)
![image](https://user-images.githubusercontent.com/52250904/141699951-708dd6ad-7adb-46e5-8481-3cb48b95ba50.png)

 
Agora para filtramos um conteúdo, temos filtros por gênero, “mostrar por” e status do conteúdo

![image](https://user-images.githubusercontent.com/52250904/141699960-cf149ae7-4543-4f50-bb7b-37d19d4f4775.png)

 
E nesta oportunidade fizemos um filtro, buscando por jogos de RPG que foram recentemente adicionados na lista.

![image](https://user-images.githubusercontent.com/52250904/141699965-80ba72e5-b75e-41fb-a91a-ae639fb1087b.png)

 
E o resultado foi como esperado. Os resultados do teste foram um sucesso como pode ser demonstrado. Uma boa melhoria futura seria a possiblidade de filtros múltiplos, filtrar por mais de um gênero por exemplo.

![image](https://user-images.githubusercontent.com/52250904/141699971-bd46e52a-94a4-4d4d-a1f7-1e501f805f39.png)


### O site deve permitir que usuário avalie determinado conteúdo em 1 até 5 estrelas 

Na tela de lista, o usuário tem acesso aos conteúdos que foram adicionados. Neste teste o objetivo é permitir que teste todas às funcionalidades da avaliação do conteúdo. Podemos adicionar o filme para a nossa lista.
 
Ao editar o filme podemos adicionar quantas estrelas quisermos.

![image](https://user-images.githubusercontent.com/52250904/141699995-61392076-4790-4d3c-81de-11726d1fd45d.png)

 
Ao salvar esse conteúdo vai para a nossa lista e ficará disponível para todos os nossos amigos ver o nosso conteúdo.
 
 ![image](https://user-images.githubusercontent.com/52250904/141700000-f2fbd55d-d2e4-4118-9425-d470bbdedddd.png)

 
 
E o resultado foi como esperado. Os resultados do teste foram um sucesso como pode ser demonstrado. Podendo assim adicionar um filme sem avaliar e avaliar de 1 até 5 estrelas. Podendo assim deixar uma ótima experiencia ao usuário. Ao colocarmos o status do filme como Concluído como abaixo e salvar.

![image](https://user-images.githubusercontent.com/52250904/141700012-9357a90b-1f03-4181-a259-01bcfd4dd0fe.png)

 

Colocarmos como concluído, o filme vem para Relatório, mostrando assim uma ótima experiencia de usabilidade para o usuário e funcionando como o esperado. 

![image](https://user-images.githubusercontent.com/52250904/141700015-74d1b9cd-9bb0-4db1-8aaf-cbac168eedb5.png)

 
### O site deve permitir que o usuário cadastre se com uma conta no site, para que assim navegue usando todas as funcionalidades 




Para validarmos o cadastramento, foi realizado os seguintes testes:
Autenticação com a conta de Usuário
1- Acessamos o site: http://nerdland-001-site1.etempurl.com/
 
 ![image](https://user-images.githubusercontent.com/52250904/141700026-6222c0be-77a0-49cf-abf5-c00faafcb5a8.png)

 
2-  O mesmo terá que criar sua conta clicando em Registre-se.

![image](https://user-images.githubusercontent.com/52250904/141700031-4c0ea97a-1597-479b-a393-e6292a4222d2.png)

 
3- Ao clicar em Registre-se, você será direcionado para a página de cadastramento, ao concluir e clicar em Salvar. 
4- Ao completar seu cadastro e salvar você será redirecionado para a tela de login.

![image](https://user-images.githubusercontent.com/52250904/141700036-6324488a-bc39-43f7-b8b4-acd01590ccdd.png)

 
5- Ao colocar o seu e-mail e senha e entra você será direcionado para a página de Dashboard. Onde terá acesso a todas às funcionalidades do sistema.

![image](https://user-images.githubusercontent.com/52250904/141700039-8362eabb-ff1d-49d7-86a4-e72aca614a9f.png)

 
Com este testes, pode-se observar que esta funcionalidade está funcionando de acordo com os requisitos especificados.


### Troca de Mensagens no chat com outros usuários

Para a realização do teste da funcionalidade do chat, foi preciso dois membros do grupo de usuário para a troca de mensagens. 
1. O chat está localizado na página “Dashboard”
2. No primeiro teste realizado, ocorreu o erro no nome do usuário, em que a palavra “undefined”:

 ![image](https://user-images.githubusercontent.com/52250904/141700045-142bbd28-b1a7-433b-a756-82febcfb6d43.png)


2. Após alguns ajustes, o nome do usuário aparece por completo:

 ![image](https://user-images.githubusercontent.com/52250904/141700046-361a562e-4f93-4397-8814-c9990ea21e87.png)


### Compatível com os principais navegadores do mercado

Foram realizados testes em 5 navegadores, sendo eles o Google Chrome, Mozilla Firefox, Microsoft Edge, Opera e Brave. Os testes tiveram sucesso, em que o site da aplicação funcionou corretamente em todos eles.

1. Google Chrome:
 
 ![image](https://user-images.githubusercontent.com/52250904/141700050-f7c32ef1-876a-4895-b430-3eaeca7b7a3f.png)


2. Mozilla Firefox:
 

![image](https://user-images.githubusercontent.com/52250904/141700052-c8365dea-b0f0-4d0f-99cf-63f9cc3e23e6.png)




3. Microsoft Edge:
 
 ![image](https://user-images.githubusercontent.com/52250904/141700056-323bed98-b3e8-4989-b1e5-ed1da772424f.png)


4. Brave:
 
![image](https://user-images.githubusercontent.com/52250904/141700058-9e42d253-1c55-4ac1-833c-2157a09b76b6.png)




5. Opera:
 
![image](https://user-images.githubusercontent.com/52250904/141700060-05205277-c6a9-4ca3-9e5f-523f97043951.png)


### O site deve permitir ao usuário visualizar o filme, jogo ou serie e anime que ele deseja com sinopse e trailer


1 - pagina de inicio barra de pesquisa, botão de lupa

![image](https://user-images.githubusercontent.com/52250904/141700064-ba6b2cb1-7003-4ccf-b95e-560837b86a8c.png)

 
2 - Todas as pesquisas relacionadas
 
 ![image](https://user-images.githubusercontent.com/52250904/141700067-55415232-8dd0-48cd-b0a0-c6b2bc5e9635.png)


3 - Detalhes do filme/serie, contendo sinopse e trailer.

![image](https://user-images.githubusercontent.com/52250904/141700069-27551e61-30c4-4d57-bd51-5e43a832ebbe.png)

 
RESULTADO - CUMPRE COM OS REQUISITOS SEM ERROS.
Não foram identificadas nenhuma falha neste requisito. É bem intuitivo, a pesquisa, simples e limpa.
 

## Conclusão
O sistema apesar de alguns bugs detectados, está funcionando de maneira estavel, os nossos amigos e familiares que testaram não relataram nenhuma particularidade em especifico,
na realidade nós que encontramos mais bugs, provavelmente por conhecermos mais das possibilidades oferecidas pelo sistema NerdLândia. Dessarte esta seção foi importantissima para que pudessemos revisar muitas funcionalidades e propor melhorias a aplicação.


