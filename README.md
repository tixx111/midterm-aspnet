## Block 3

If a task is completed, in the future we might add a NotificationService that sends an email.

There are two possible ways to connect the services.

The first option is synchronous communication using HTTP/REST. In this case the Task Service sends a request to NotificationService and waits for the response.

The second option is asynchronous communication using a message broker. When a task is completed, the Task Service publishes a TaskCompleted event, and NotificationService processes it later.

The asynchronous approach is usually better for microservices.

First, the services are less dependent on each other. If the notification service is unavailable for a short time, the task service can still work.

Second, it is easier to scale. Multiple workers can process notifications.

Third, message brokers can store messages and deliver them later, which makes the system more reliable.

Technologies that can be used for this are RabbitMQ, Kafka, or Azure Service Bus.

In general, asynchronous communication is more suitable for microservice systems, while HTTP/REST is simpler but not as reliable.
