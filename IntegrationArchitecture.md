# Task Completion Integration Recommendation

If a separate NotificationService must send an email when a task is completed, the recommended integration pattern is asynchronous messaging rather than a synchronous HTTP call from the Task Tracker API.

## Synchronous integration

With synchronous integration, the Task Tracker API would call the NotificationService directly over HTTP/REST during task completion.

Benefits:

- Simpler to understand initially.
- Immediate request/response flow.

Drawbacks:

- Tight coupling between services.
- Higher latency for the task completion endpoint.
- A notification outage can break or delay task completion.
- Harder to scale independently under load.

## Asynchronous integration

With asynchronous integration, the Task Tracker API publishes a `TaskCompleted` event to a message broker after `CompleteTask()` succeeds. The NotificationService subscribes to that event and sends the email independently.

Benefits:

- Loose coupling: the task service does not need the notification service to be online.
- Scalability: multiple consumers can process completion events independently.
- Reliability: brokers can persist and retry messages, reducing the chance of lost notifications.
- Extensibility: other services can subscribe later without changing the Task Tracker API.

Recommended technologies:

- RabbitMQ for straightforward queue-based event delivery.
- Kafka for high-throughput event streaming and durable event logs.
- Azure Service Bus for managed cloud messaging in Azure environments.

In short: use asynchronous event-driven integration for production microservice communication, and treat HTTP/REST as a simpler synchronous comparison rather than the preferred design for task-completion notifications.
