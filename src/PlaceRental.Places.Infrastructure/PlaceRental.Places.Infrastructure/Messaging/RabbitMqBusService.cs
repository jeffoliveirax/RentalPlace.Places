
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;
using System.Text.RegularExpressions;

namespace PlaceRental.Places.Infrastructure.Messaging
{
    public partial class RabbitMqBusService : IBusService
    {
        private readonly IModel _channel;

        const string EXCHANGE = "places-service";

        public RabbitMqBusService()
        {
            var connectionFactory = new ConnectionFactory
            {
                HostName = "localhost"
            };

            var connection = connectionFactory.CreateConnection("places-service-publish");

            _channel = connection.CreateModel();
        }

        public void Publish<T>(T message)
        {
            var routingKey = ToSnakeHyphenCase(message);

            var json = JsonConvert.SerializeObject(message);
            var byteArray = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(EXCHANGE, routingKey, null, byteArray);
        }

        private string ToSnakeHyphenCase(object obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            string className = obj.GetType().Name;

            string snakeHyphenCase = ClassNameRegex().Replace(className, "$1-$2").ToLower();

            return snakeHyphenCase;
        }

        [GeneratedRegex("([a-z])([A-Z])")]
        private static partial Regex ClassNameRegex();
    }
}
