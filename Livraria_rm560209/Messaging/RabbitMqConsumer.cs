using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Microsoft.Extensions.Hosting;

namespace Livraria_rm560209.Messaging
{
    public class RabbitMqConsumer : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost"
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: "livro-criado",
                durable: false,
                exclusive: false,
                autoDelete: false
            );

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                Console.WriteLine("Mensagem recebida:");
                Console.WriteLine(message);

                channel.BasicAck(ea.DeliveryTag, false);
            };

            channel.BasicConsume(
                queue: "livro-criado",
                autoAck: false,
                consumer: consumer
            );

            return Task.CompletedTask;
        }
    }
}