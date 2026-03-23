### CP01 – Addvanced Business Development with .NET 

 

Nome: Rodrigo Paes Morales 

Rm: 560209 

 

# RESPOSTAS — API REST + Oracle + RabbitMQ 

## Sobre API e HTTP 

### 3.1) Explique a diferença entre os códigos HTTP 200, 201, 204 e 404. Em qual situação cada um é retornado no seu Controller? 

200: Bem-sucedido,  
201: Criado 
204: Sucesso, porém sem retorno ao usuário 
404: Objeto não encontrado 

No Controller estão sendo usados assim: 

GET : retorna 200  
GET by id : retorna  200 ou 404  
POST : retorna 201  
PUT : retorna  204  
DELETE : retorna 204 ou 404 

 

### 3.2) O que o atributo [ApiController] faz? O que acontece se você enviar um JSON com o campo obrigatório vazio? 

Ele valida automaticamente os dados recebidos, retornando erro 400 caso os dados obrigatórios estiverem faltando.
Se enviarmos o Json com um campo que obrigatório vazio a api retorna automaticamente o erro 400 que é o Bad Request 

 

### 3.3) Por que o método GetById retorna NotFound() em vez de retornar null? Qual a diferença para o cliente da API? 

Retorna 404 pois o recurso consultado não existe, caso contrário retornaria código 200, que sugere que a consulta foi bem-sucedida.
Para o cliente faz diferença pois caso retorne 404 ele irá entender que o recurso não foi encontrado junto com uma mensagem da api que pode retornar “não encontrado” 
que faria o usuário entender muito mais fácil,se retornasse null o usuário ficaria sem saber o que aconteceu pois vai retornar 200 porém com o json vazio 

 

## Sobre Entity Framework Core 

### 3.4) O que é o Change Tracker do EF Core? Explique o que acontece internamente quando você chama _ctx.SeuDbSet.Add(objeto) seguido de SaveChangesAsync(). 

É responsável por monitorar o estado das entidades dentro do contexto. Ele acompanha quais objetos foram adicionados, modificados ou removidos, para saber exatamente o que precisa 
ser mantido no banco de dados. 
Quando o _ctx.SeuDbSet.Add(objeto) é chamado o EF Core não insere imediatamente o dado no banco, ele registra esse objeto no Change Tracker e marca seu estado como “Added”,
e indica que ele deve ser adicionado 

 

### 3.5) Qual a diferença entre FindAsync(id) e ToListAsync()? Qual SQL cada um gera? 

O FindAsync(id): busca por chave primária, ou seja, só retorna o objeto que foi consultado. 

O ToListAsync(): busca todos os objetos criados naquela tabela 

 

### 3.6) Por que usamos EntityState.Modified no PUT ao invés de buscar o objeto primeiro e alterar campo a campo? 

É usado para indicar ao Entity Framework que a entidade inteira foi alterada e deve ser atualizada no banco de dados. Assim não é necessário buscar o objeto e modificar 
campo a campo  

Quando é definido o estado Modified, o EF core passa a considerar todos os campos como alterados e gera diretamente um comando UPDATE, tornando o processo mais simples 
e evitando consultas adicionais do banco 

 

## Sobre Mensageria 

### 3.7) Qual a diferença entre comunicação síncrona e assíncrona? Dê um exemplo real (fora do projeto) de cada uma. 

Comunicação síncrona: é em que o cliente faz uma requisição e precisa aguardar a resposta para continuar o processamento 

Comunicação assíncrona: permite que a requisição seja enviada sem a necessidade de esperar uma resposta imediata, permitindo que outras tarefas continuem sendo executadas 

Exemplo real: 

Síncrona: uma compra online em que o sistema precisa confirmar o pagamento antes de finalizar o pedido 

Assíncrona: o envio de um e-mail após o cadastro, que pode ser processado depois sem bloquear o usuário de continuar fazendo outras coisas 

### 3.8) O que é o ACK (Acknowledge) no RabbitMQ? O que acontece se o Consumer processar a mensagem mas NÃO enviar o ACK? 

É a confirmação enviada pelo Consumer indicando que a mensagem foi processada com sucesso 

Caso o Consumer não envie o ACK, o RabbitMQ entende que a mensagem não foi concluída e pode reenviá-la para outro Consumer ou para ele novamente, o que pode causar processamento
duplicado 

### 3.9) Por que o RabbitMqConsumer herda de BackgroundService e não de ControllerBase? Qual a diferença de ciclo de vida? 

Porque ele precisa rodar continuamente em segundo plano, consumindo mensagens da fila de forma independente de requisições HTTP 

O BackgroundService possui um ciclo de vida contínuo dentro da aplicação, sendo iniciado junto com a API e permanecendo ativo enquanto ela estiver em execução 

### 3.10) Se o RabbitMQ estiver fora do ar no momento do POST, o que acontece? O produto é salvo no Oracle? A API retorna erro? Sugira uma melhoria para tratar esse caso. 

Caso isso ocorra o produto ainda pode ser salvo no banco de dados, mas pode ocorrer erro ao tentar enviar a mensagem para a fila. 

A APi pode retornar um erro ou até sucesso dependendo de como ela foi implementada.

Uma melhoria seria tratar esse cenário com um try/catch, registrar logs de erro e implementar uma fila intermediaria para garantir que a mensagem não seja perdida. 

 

 