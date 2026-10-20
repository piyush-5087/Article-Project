namespace Blocks.Messaging;

public class RabbitMqOptions
{
    public string Host {  get; set; } = "localhost"; // default to localhost
    public string UserName { get; set; } = "guest";  // default RabbitMQ username
    public string Password { get; set; } = "guest";  // default RabbitMQ password
    public string VirtualHost { get; set; } = "/";   // Default RabbitMq virtualHost
} 
