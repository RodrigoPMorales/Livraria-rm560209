using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Livraria_rm560209.Messaging
{
    public static class RabbitMqProducer
    {
        public static void Publish<T>(T message)
        {
            try
            {
                Console.WriteLine("Iniciando envio para RabbitMQ...");

                var factory = new ConnectionFactory()
                {
                    HostName = "127.0.0.1",
                    Port = 5672,
                    UserName = "guest",
                    Password = "guest"
                };

                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.QueueDeclare(
                    queue: "livro-criado",
                    durable: false,
                    exclusive: false,
                    autoDelete: false
                );

                var json = JsonSerializer.Serialize(message);
                var body = Encoding.UTF8.GetBytes(json);

                channel.BasicPublish(
                    exchange: "",
                    routingKey: "livro-criado",
                    basicProperties: null,
                    body: body
                );

                Console.WriteLine("Mensagem enviada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERRO ao enviar mensagem: " + ex.Message);
            }
        }
    }
}