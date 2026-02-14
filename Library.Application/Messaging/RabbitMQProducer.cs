//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using RabbitMQ.Client;
//using System.Text.Json;
//namespace Library.Infrastructure.Messaging
//{
    

//        public class RabbitMqProducer
//        {
//            private readonly string _hostname = "localhost";
//            private readonly string _queueName = "borrow_requests";

//            public void SendMessage<T>(T message)
//            {
//                var factory = new ConnectionFactory() { HostName = _hostname };
//                using var connection = factory.CreateConnection();
//                using var channel = connection.CreateModel();

//                channel.QueueDeclare(queue: _queueName, durable: false, exclusive: false, autoDelete: false);

//                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
//                channel.BasicPublish(exchange: "", routingKey: _queueName, body: body);
//            }
//        }
//    }
