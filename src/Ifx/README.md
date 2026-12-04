# Ifx

The `Ifx` package contains the cross-platform runtime, general integrations,
Azure integrations, and Windows MSMQ integration. The project builds for
`net10.0` and `net10.0-windows`; Windows-only MSMQ source and its dependency are
included only in the Windows target. Provider sources live under their owning capabilities.

The package includes framework contracts and primitives, including component response contracts with independent success, error, and fault metadata; filtering and query
composition, pipelines and proxies, archiving, local storage and secrets,
in-memory messaging, EF Core, FTP, S3, Kafka, RabbitMQ, Redis, gRPC, OpenTelemetry,
Azure configuration and identity, Azure storage and messaging, Key Vault, and
MSMQ support. The unified package has a broader dependency graph than the former
provider packages. Review the provider guides before registering integrations.

- [EF Core filtering](Querying/EntityFrameworkCore/Filtering/README.md), [gRPC](Transport/Grpc/README.md) and [storage](Storage/README.md)
- [Azure Service Bus](Messaging/ServiceBus/README.md), [Blob Storage](Storage/Blob/README.md), [Table Storage](Storage/Table/README.md) and [Key Vault](Secrets/Azure/KeyVault/README.md)
- [Windows MSMQ](Messaging/Msmq/README.md)
- [Project ownership and migration](../../docs/architecture/root-library-consolidation.md)
