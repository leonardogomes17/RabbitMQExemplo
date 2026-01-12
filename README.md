
INSTALAR RABBITMQ no Docker procurar doc oficial Docker Hub => RabbitMq

run -d --name rabbitMQExemplo -p 15672:15672 -p 5672:5672 rabbitmq:3-management

//Usuário e senha Default do RabbitMQ
guest
guest

Direct
Roteia mensagens com base em uma chave de roteamento exata.
Exemplo : Enviar uma tarefa para um serviço específico (ex: "Serviço de Email").

Fanout	: Transmite a mensagem para todas as filas que conhece.	
Exemplo : Notificações em tempo real para múltiplos usuários ou serviços.

Topic	Roteia mensagens com base em padrões/curingas (ex: log.critico.*).	
Exemplo: Filtragem complexa onde você só quer tipos específicos de dados.

Headers	Usa atributos do cabeçalho da mensagem em vez da chave de roteamento.	
Exemplo: Quando o roteamento depende de múltiplos critérios técnicos.
