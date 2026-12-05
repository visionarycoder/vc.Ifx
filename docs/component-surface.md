---
title: Ifx runtime API index
doc_type: reference
status: active
last_updated: 2026-12-04
---

# Ifx runtime API index

This index lists public top-level types in the Ifx runtime, grouped by declared namespace. Links open the owning file, including overloads and XML documentation. The operations column lists distinct public method names declared directly on the type. The source defines signatures, properties and nested types. The Windows target adds MSMQ. Compiler marker attributes are linked into Ifx from the generator source tree.

See the [runtime guide](../src/Ifx/README.md), [component contracts](../src/Ifx/Contracts.md) and [interceptor order and ownership](../src/Ifx/Proxy/Interceptors/README.md) for usage and behavior.

## vc.Ifx

| Type | Declared operations |
| --- | --- |
| [Enumeration](../src/Ifx/Enumeration.cs) | `ToString` |
| [GlobalConstants](../src/Ifx/GlobalConstants.cs) | — |
| [IEntityIdentifier](../src/Ifx/IEntityIdentifier.cs) | — |
| [IInterceptor](../src/Ifx/IInterceptor.cs) | `InvokeAsync` |
| [IMetrics](../src/Ifx/IMetrics.cs) | `IncrementCounter`, `ObserveHistogram` |
| [InterceptorServiceCollectionExtensions](../src/Ifx/InterceptorServiceCollectionExtensions.cs) | `AddInterceptor` |
| [IPrimitiveValue](../src/Ifx/IPrimitiveValue.cs) | — |
| [IPrimitiveValue&lt;out TValue&gt;](../src/Ifx/IPrimitiveValueOfT.cs) | — |
| [ISerializer](../src/Ifx/ISerializer.cs) | `Deserialize`, `Serialize` |
| [ISpan](../src/Ifx/ISpan.cs) | `End`, `SetTag` |
| [ITracer](../src/Ifx/ITracer.cs) | `StartSpan` |
| [SystemTextJsonSerializer](../src/Ifx/SystemTextJsonSerializer.cs) | `Deserialize`, `Serialize` |

## vc.Ifx.Archiving

| Type | Declared operations |
| --- | --- |
| [ArchiveEntry](../src/Ifx/Archiving/ArchiveEntry.cs) | — |
| [ArchiveExtractionOptions](../src/Ifx/Archiving/ArchiveExtractionOptions.cs) | — |
| [ArchiveExtractionResult](../src/Ifx/Archiving/ArchiveExtractionResult.cs) | — |
| [IArchiveProvider](../src/Ifx/Archiving/IArchiveProvider.cs) | `CanRead`, `ExtractAsync`, `ListEntriesAsync` |

## vc.Ifx.Archiving.GZip

| Type | Declared operations |
| --- | --- |
| [GZipArchive](../src/Ifx/Archiving/GZip/GZipArchive.cs) | `CanRead`, `ExtractAsync`, `ListEntriesAsync` |
| [ServiceCollectionExtensions](../src/Ifx/Archiving/GZip/ServiceCollectionExtensions.cs) | `AddGZipArchiveProvider` |

## vc.Ifx.Archiving.SevenZip

| Type | Declared operations |
| --- | --- |
| [ServiceCollectionExtensions](../src/Ifx/Archiving/SevenZip/ServiceCollectionExtensions.cs) | `AddSevenZipArchiving` |
| [SevenZipArchive](../src/Ifx/Archiving/SevenZip/SevenZipArchive.cs) | `CanRead`, `ExtractAsync`, `ListEntriesAsync` |

## vc.Ifx.Archiving.Tar

| Type | Declared operations |
| --- | --- |
| [ServiceCollectionExtensions](../src/Ifx/Archiving/Tar/ServiceCollectionExtensions.cs) | `AddTarArchiveProvider` |
| [TarArchive](../src/Ifx/Archiving/Tar/TarArchive.cs) | `CanRead`, `ExtractAsync`, `ListEntriesAsync` |

## vc.Ifx.Archiving.Zip

| Type | Declared operations |
| --- | --- |
| [ServiceCollectionExtensions](../src/Ifx/Archiving/Zip/ServiceCollectionExtensions.cs) | `AddZipArchiveProvider` |
| [ZipArchive](../src/Ifx/Archiving/Zip/ZipArchive.cs) | `CanRead`, `ExtractAsync`, `ListEntriesAsync` |

## vc.Ifx.Caching

| Type | Declared operations |
| --- | --- |
| [ICache](../src/Ifx/Caching/ICache.cs) | `SetAsync`, `TryGetAsync` |

## vc.Ifx.Collections

| Type | Declared operations |
| --- | --- |
| [CollectionExtensions](../src/Ifx/Collections/CollectionExtensions.cs) | `AddIf`, `AddRange`, `HasAny`, `IsNullOrEmpty`, `RemoveWhere`, `TryGetElement` |
| [DictionaryExtensions](../src/Ifx/Collections/DictionaryExtensions.cs) | `AddOrUpdate`, `AddToList`, `ForEach`, `GetOrAdd`, `IncrementValue`, `Invert`, `IsNullOrEmpty`, `Merge`, `RemoveRange`, `ToDictionary`, `ToImmutableDictionary`, `ToReadOnlyDictionary`, `TransformValues`, `TryRemove`, `TryUpdate`, `Where` |
| [EnumerableExtensions](../src/Ifx/Collections/EnumerableExtensions.cs) | `Batch`, `ContainsDuplicates`, `DistinctBy`, `ForEach`, `IndexOf`, `IsNullOrEmpty`, `Shuffle`, `ToDelimitedString`, `ToDictionary`, `ToReadOnlyCollection`, `TryFirst`, `TryLast`, `WithIndex` |
| [HashSetExtensions](../src/Ifx/Collections/HashSetExtensions.cs) | `AddRange`, `ContainsAll`, `ContainsAny`, `RemoveRange` |

## vc.Ifx.Component

| Type | Declared operations |
| --- | --- |
| [ComponentBase&lt;T&gt;](../src/Ifx/Component/ComponentBase.cs) | `Dispose` |
| [ComponentRequest](../src/Ifx/Component/ComponentRequest.cs) | — |
| [ComponentRequest&lt;T&gt;](../src/Ifx/Component/ComponentRequestOfT.cs) | — |
| [ComponentRequestBase](../src/Ifx/Component/ComponentRequestBase.cs) | — |
| [ComponentResponse](../src/Ifx/Component/ComponentResponse.cs) | — |
| [ComponentResponse&lt;T&gt;](../src/Ifx/Component/ComponentResponseOfT.cs) | — |
| [ComponentResult](../src/Ifx/Component/ComponentResult.cs) | `Failure`, `Match`, `Success` |
| [ComponentResult&lt;T&gt;](../src/Ifx/Component/ComponentResultOfT.cs) | `Failure`, `Map`, `MapAsync`, `Match`, `Success` |
| [ComponentResultBase](../src/Ifx/Component/ComponentResultBase.cs) | — |
| [ResponseCode](../src/Ifx/Component/ResponseCode.cs) | `IsValid`, `ToString`, `TryCreate` |

## vc.Ifx.Configuration

| Type | Declared operations |
| --- | --- |
| [ConfigurationProvider](../src/Ifx/Configuration/ConfigurationProvider.cs) | `GetAllValues`, `GetAllValuesAsync`, `GetSection`, `GetSectionAsync`, `GetValue`, `GetValueAsync`, `Refresh`, `RefreshAsync`, `SetValue`, `SetValueAsync` |
| [ConfigurationProviderOptions](../src/Ifx/Configuration/ConfigurationProviderOptions.cs) | — |
| [ConfigurationProviderOptionsExtensions](../src/Ifx/Configuration/ConfigurationProviderOptionsExtensions.cs) | `Validate` |
| [ConnectionString](../src/Ifx/Configuration/ConnectionString.cs) | `Equals`, `GetHashCode`, `ToString` |
| [DataConfigurationExtensions](../src/Ifx/Configuration/DataConfigurationExtensions.cs) | `AddConnectionString`, `AddConnectionStringFromSecretAsync`, `AddNamedConnectionString` |
| [IConfigurationProvider](../src/Ifx/Configuration/IConfigurationProvider.cs) | `GetAllValues`, `GetAllValuesAsync`, `GetSection`, `GetSectionAsync`, `GetValue`, `GetValueAsync`, `Refresh`, `RefreshAsync`, `SetValue`, `SetValueAsync` |

## vc.Ifx.Configuration.Azure.AppConfiguration

| Type | Declared operations |
| --- | --- |
| [AzureConfigurationExtensions](../src/Ifx/Configuration/Azure/AppConfiguration/AzureConfigurationExtensions.cs) | `AddAzureAppConfiguration` |
| [AzureConfigurationProvider](../src/Ifx/Configuration/Azure/AppConfiguration/AzureConfigurationProvider.cs) | `GetSection`, `GetValue`, `Refresh`, `RefreshAsync`, `SetValue` |
| [AzureConfigurationProviderOptions](../src/Ifx/Configuration/Azure/AppConfiguration/AzureConfigurationProviderOptions.cs) | — |
| [AzureConfigurationProviderOptionsExtensions](../src/Ifx/Configuration/Azure/AppConfiguration/AzureConfigurationProviderOptionsExtensions.cs) | `ApplyTo`, `Validate` |

## vc.Ifx.Configuration.Local

| Type | Declared operations |
| --- | --- |
| [LocalConfigurationProvider](../src/Ifx/Configuration/Local/LocalConfigurationProvider.cs) | `GetSection`, `GetValue`, `Refresh`, `RefreshAsync`, `SetValue`, `UpdateSection` |
| [LocalConfigurationProviderOptions](../src/Ifx/Configuration/Local/LocalConfigurationProviderOptions.cs) | — |
| [LocalConfigurationProviderOptionsExtensions](../src/Ifx/Configuration/Local/LocalConfigurationProviderOptionsExtensions.cs) | `Validate` |

## vc.Ifx.Conversion

| Type | Declared operations |
| --- | --- |
| [TypeExtensions](../src/Ifx/Conversion/TypeExtensions.cs) | `AsBoolean`, `AsBooleanOrNull`, `AsByte`, `AsByteArray`, `AsByteOrNull`, `AsChar`, `AsCharOrNull`, `AsDateTime`, `AsDateTimeOffset`, `AsDateTimeOffsetOrNull`, `AsDateTimeOrNull`, `AsDecimal`, `AsDecimalOrNull`, `AsDouble`, `AsDoubleOrNull`, `AsEnum`, `AsEnumOrNull`, `AsFloat`, `AsFloatOrNull`, `AsGuid`, `AsGuidOrNull`, `AsInteger`, `AsIntegerOrNull`, `AsList`, `AsLong`, `AsLongOrNull`, `AsShort`, `AsShortOrNull`, `AsString`, `AsStringOrNull`, `AsTimeSpan`, `AsTimeSpanOrNull`, `AsTypeOrNull`, `AsValueTypeOrNull`, `GetUnderlyingType`, `IsOfType` |

## vc.Ifx.Data

| Type | Declared operations |
| --- | --- |
| [IRepository&lt;TEntity, in TKey&gt;](../src/Ifx/Data/IRepository.cs) | `AddAsync`, `AddRangeAsync`, `AnyAsync`, `CountAsync`, `FindAsync`, `FirstOrDefaultAsync`, `GetAllAsync`, `GetByIdAsync`, `RemoveAsync`, `RemoveByIdAsync`, `RemoveRangeAsync`, `UpdateAsync` |
| [IUnitOfWork](../src/Ifx/Data/IUnitOfWork.cs) | `BeginTransactionAsync`, `CommitTransactionAsync`, `Repository`, `RollbackTransactionAsync`, `SaveChangesAsync` |

## vc.Ifx.Errors

| Type | Declared operations |
| --- | --- |
| [Error](../src/Ifx/Errors/Error.cs) | — |
| [ErrorCollection](../src/Ifx/Errors/ErrorCollection.cs) | `GetEnumerator` |
| [Fault](../src/Ifx/Errors/Fault.cs) | — |
| [FaultCollection](../src/Ifx/Errors/FaultCollection.cs) | `GetEnumerator` |
| [IsRecoverableError](../src/Ifx/Errors/IsRecoverableError.cs) | `Equals`, `FromName`, `FromValue`, `GetHashCode` |
| [IsRecoverableErrorSpecification](../src/Ifx/Errors/IsRecoverableErrorSpecification.cs) | — |

## vc.Ifx.Filtering

| Type | Declared operations |
| --- | --- |
| [CollectionOperator](../src/Ifx/Filtering/CollectionOperator.cs) | — |
| [ComparisonOperator](../src/Ifx/Filtering/ComparisonOperator.cs) | — |
| [ExpressionToFilterNode](../src/Ifx/Filtering/ExpressionToFilterNode.cs) | `Translate` |
| [Filter](../src/Ifx/Filtering/Filter.cs) | `For` |
| [FilterBuilder&lt;T&gt;](../src/Ifx/Filtering/FilterBuilder.cs) | `All`, `And`, `AndIf`, `AndNot`, `Any`, `Between`, `Build`, `BuildNode`, `CompareMembers`, `Contains`, `EndsWith`, `Equal`, `GreaterThan`, `GreaterThanOrEqual`, `HasElements`, `In`, `IsEmpty`, `IsFalse`, `IsNotEmpty`, `IsNotNull`, `IsNull`, `IsNullOrWhiteSpace`, `IsTrue`, `LessThan`, `LessThanOrEqual`, `None`, `Not`, `NotBetween`, `NotEqual`, `NotIn`, `OnDate`, `Or`, `OrIf`, `OrNot`, `StartsWith`, `Where`, `WhereIf` |
| [FilterCollectionCondition](../src/Ifx/Filtering/FilterCollectionCondition.cs) | — |
| [FilterCombination](../src/Ifx/Filtering/FilterCombination.cs) | — |
| [FilterCondition](../src/Ifx/Filtering/FilterCondition.cs) | — |
| [FilterConstant](../src/Ifx/Filtering/FilterConstant.cs) | — |
| [FilterExpression](../src/Ifx/Filtering/FilterExpression.cs) | `Create` |
| [FilterGroup](../src/Ifx/Filtering/FilterGroup.cs) | — |
| [FilterGroupBuilder&lt;T&gt;](../src/Ifx/Filtering/FilterGroupBuilder.cs) | `And`, `Not`, `Or`, `Where` |
| [FilterMap&lt;TContract, TEntity&gt;](../src/Ifx/Filtering/FilterMap.cs) | `Create`, `Translate` |
| [FilterMemberComparison](../src/Ifx/Filtering/FilterMemberComparison.cs) | — |
| [FilterNegation](../src/Ifx/Filtering/FilterNegation.cs) | — |
| [FilterNode](../src/Ifx/Filtering/FilterNode.cs) | — |
| [FilterOperation](../src/Ifx/Filtering/FilterOperation.cs) | — |
| [FilterPolicy&lt;T&gt;](../src/Ifx/Filtering/FilterPolicy.cs) | `Create`, `Validate` |
| [FilterSpec&lt;T&gt;](../src/Ifx/Filtering/FilterSpec.cs) | `And`, `Apply`, `Create`, `FromFilterNode`, `IsSatisfiedBy`, `Not`, `Or`, `ToFilterNode`, `Where` |
| [IFilterExecutionStrategy](../src/Ifx/Filtering/IFilterExecutionStrategy.cs) | `Apply` |
| [PocoFilterExecutionStrategy](../src/Ifx/Filtering/PocoFilterExecutionStrategy.cs) | `Apply` |
| [StringOperator](../src/Ifx/Filtering/StringOperator.cs) | — |

## vc.Ifx.Finance

| Type | Declared operations |
| --- | --- |
| [Currency](../src/Ifx/Finance/Currency.cs) | `ToString` |
| [Money](../src/Ifx/Finance/Money.cs) | `Add`, `Apply`, `Create`, `Parse`, `Round`, `Subtract`, `ToString`, `TryParse`, `Zero` |
| [NonNegativeAmount&lt;TOwner&gt;](../src/Ifx/Finance/NonNegativeAmount.cs) | `Create`, `Equals`, `GetHashCode`, `Parse`, `ToString`, `TryParse` |

## vc.Ifx.Framework

| Type | Declared operations |
| --- | --- |
| [FrameworkInfoProvider](../src/Ifx/Framework/FrameworkInfoProvider.cs) | — |
| [IFrameworkInfoProvider](../src/Ifx/Framework/IFrameworkInfoProvider.cs) | — |

## vc.Ifx.Hosting.AspNetCore.HealthChecks

| Type | Declared operations |
| --- | --- |
| [DistributedCacheHealthCheck](../src/Ifx/Hosting/AspNetCore/HealthChecks/DistributedCacheHealthCheck.cs) | `CheckHealthAsync` |
| [IfxHealthCheckExtensions](../src/Ifx/Hosting/AspNetCore/HealthChecks/IfxHealthCheckExtensions.cs) | `AddDistributedCacheHealthCheck`, `AddKafkaBrokerHealthCheck`, `AddS3BucketHealthCheck` |
| [KafkaBrokerHealthCheck](../src/Ifx/Hosting/AspNetCore/HealthChecks/KafkaBrokerHealthCheck.cs) | `CheckHealthAsync` |
| [S3BucketHealthCheck](../src/Ifx/Hosting/AspNetCore/HealthChecks/S3BucketHealthCheck.cs) | `CheckHealthAsync` |

## vc.Ifx.Hosting.AspNetCore.Observability

| Type | Declared operations |
| --- | --- |
| [IfxOpenTelemetryExtensions](../src/Ifx/Hosting/AspNetCore/Observability/IfxOpenTelemetryExtensions.cs) | `AddOpenTelemetry` |

## vc.Ifx.Hosting.AspNetCore.Proxies.Identification

| Type | Declared operations |
| --- | --- |
| [EntityIdModelBinder](../src/Ifx/Hosting/AspNetCore/Proxies/Identification/EntityIdModelBinder.cs) | `BindModelAsync` |
| [EntityIdModelBinderProvider](../src/Ifx/Hosting/AspNetCore/Proxies/Identification/EntityIdModelBinderProvider.cs) | `GetBinder` |

## vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors

| Type | Declared operations |
| --- | --- |
| [ProxyInterceptorExtensions](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/ProxyInterceptorExtensions.cs) | `AddAuditingInterceptor`, `AddAuditSink`, `AddAuthorizationPolicy`, `AddCacheHitAuditing`, `AddCachingInterceptor`, `AddCorrelationInterceptor`, `AddJwtBearerEnricher`, `AddLoggingInterceptor`, `AddProxyCache`, `AddProxyInterceptors`, `AddResilienceInterceptor`, `AddRetryInterceptor`, `AddSecurityEnricher`, `AddSecurityInterceptor`, `AddTelemetryInterceptor` |

## vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors.Authentication

| Type | Declared operations |
| --- | --- |
| [AuthenticationExtensions](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Authentication/AuthenticationExtensions.cs) | `AddAuthenticationInterceptors`, `AddAuthenticationWithValidation`, `AddCompleteAuthentication`, `AddJwtAuthentication`, `AddKeyVaultJwtAuthentication`, `AddTenantContext`, `AddTokenProvider`, `AddUserContext`, `ReplaceTenantContextProvider`, `ReplaceTokenProvider`, `ReplaceUserContextProvider`, `UseDefaultAuthenticationProviders` |
| [DefaultTenantContextProvider](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Authentication/DefaultTenantContextProvider.cs) | `GetCurrentTenantAsync`, `GetTenantContextAsync`, `GetTenantId`, `GetTenantIdAsync`, `IsTenantValid`, `SwitchTenant`, `ValidateTenantContextAsync` |
| [DefaultUserContextProvider](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Authentication/DefaultUserContextProvider.cs) | `GetCurrentUserAsync`, `GetUserAsync`, `HasPermission`, `IsInRole`, `ValidateUserContextAsync` |

## vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors.Security

| Type | Declared operations |
| --- | --- |
| [SecurityInterceptorExtensions](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Security/SecurityInterceptorExtensions.cs) | `AddJwtBearerInterceptor`, `AddJwtBearerInterceptorFromSecret`, `AddJwtBearerInterceptorWithStaticToken` |

## vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors.Security.Web

| Type | Declared operations |
| --- | --- |
| [JwtBearerEnricher](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Security/Web/JwtBearerEnricher.cs) | `EnrichAsync` |
| [JwtBearerInterceptor](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Security/Web/JwtBearerInterceptor.cs) | `InvokeAsync` |
| [WebJwtInterceptor](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Security/Web/WebJwtInterceptor.cs) | `InvokeAsync` |
| [WebJwtOptions](../src/Ifx/Hosting/AspNetCore/Proxies/Interceptors/Security/Web/WebJwtOptions.cs) | — |

## vc.Ifx.Hosting.AspNetCore.WebApi.DependencyInjection

| Type | Declared operations |
| --- | --- |
| [WebApiServiceCollectionExtensions](../src/Ifx/Hosting/AspNetCore/WebApi/DependencyInjection/WebApiServiceCollectionExtensions.cs) | `AddWebApi`, `AddWebApiExceptionHandling`, `UseWebApiExceptionHandling` |

## vc.Ifx.Hosting.AspNetCore.WebApi.ExceptionHandling

| Type | Declared operations |
| --- | --- |
| [GlobalExceptionHandler](../src/Ifx/Hosting/AspNetCore/WebApi/ExceptionHandling/GlobalExceptionHandler.cs) | `TryHandleAsync` |
| [IProblemDetailsExceptionMapper](../src/Ifx/Hosting/AspNetCore/WebApi/ExceptionHandling/IProblemDetailsExceptionMapper.cs) | `Map` |
| [ProblemDetailsExceptionMapper](../src/Ifx/Hosting/AspNetCore/WebApi/ExceptionHandling/ProblemDetailsExceptionMapper.cs) | `Map` |
| [ProblemDetailsExceptionMapping](../src/Ifx/Hosting/AspNetCore/WebApi/ExceptionHandling/ProblemDetailsExceptionMapping.cs) | — |
| [WebApiExceptionHandlingOptions](../src/Ifx/Hosting/AspNetCore/WebApi/ExceptionHandling/WebApiExceptionHandlingOptions.cs) | `Map` |

## vc.Ifx.Hosting.AspNetCore.WebApi.Resilience

| Type | Declared operations |
| --- | --- |
| [IWebApiResiliencePipelineFactory](../src/Ifx/Hosting/AspNetCore/WebApi/Resilience/IWebApiResiliencePipelineFactory.cs) | `CreatePipeline` |
| [IWebApiTransientFailureClassifier](../src/Ifx/Hosting/AspNetCore/WebApi/Resilience/IWebApiTransientFailureClassifier.cs) | `IsTransient` |
| [WebApiResilienceOptions](../src/Ifx/Hosting/AspNetCore/WebApi/Resilience/WebApiResilienceOptions.cs) | — |
| [WebApiResiliencePipelineFactory](../src/Ifx/Hosting/AspNetCore/WebApi/Resilience/WebApiResiliencePipelineFactory.cs) | `CreatePipeline` |
| [WebApiTransientFailureClassifier](../src/Ifx/Hosting/AspNetCore/WebApi/Resilience/WebApiTransientFailureClassifier.cs) | `IsTransient` |

## vc.Ifx.Hosting.AspNetCore.WebApi.Responses

| Type | Declared operations |
| --- | --- |
| [HttpResponseCatalog](../src/Ifx/Hosting/AspNetCore/WebApi/Responses/HttpResponseCatalog.cs) | `CanWriteBody`, `Get`, `TryGet` |
| [HttpResponseDefinition](../src/Ifx/Hosting/AspNetCore/WebApi/Responses/HttpResponseDefinition.cs) | — |
| [HttpRetryability](../src/Ifx/Hosting/AspNetCore/WebApi/Responses/HttpRetryability.cs) | — |

## vc.Ifx.Hosting.Maui.ExceptionHandling

| Type | Declared operations |
| --- | --- |
| [MauiExceptionHandlingExtensions](../src/Ifx/Hosting/Maui/ExceptionHandling/MauiExceptionHandlingExtensions.cs) | `UseIfxExceptionHandling` |

## vc.Ifx.Identification

| Type | Declared operations |
| --- | --- |
| [EntityIdentifier&lt;TEntity, TKey&gt;](../src/Ifx/Identification/EntityIdentifier.cs) | `Create`, `Parse`, `ToString`, `TryParse` |
| [EntityIdentifierJsonConverterFactory](../src/Ifx/Identification/EntityIdentifierJsonConverterFactory.cs) | `CanConvert`, `CreateConverter` |
| [Identity&lt;T&gt;](../src/Ifx/Identification/Identity.cs) | `Create`, `New`, `NewRandom`, `Parse`, `ToString`, `TryParse` |
| [IdentityJsonConverterFactory](../src/Ifx/Identification/IdentityJsonConverterFactory.cs) | `CanConvert`, `CreateConverter` |

## vc.Ifx.Logging

| Type | Declared operations |
| --- | --- |
| [LogCritical](../src/Ifx/Logging/LogCritical.cs) | — |
| [LogDebug](../src/Ifx/Logging/LogDebug.cs) | — |
| [LogError](../src/Ifx/Logging/LogError.cs) | — |
| [LoggingOptions](../src/Ifx/Logging/LoggingOptions.cs) | — |
| [LogInformation](../src/Ifx/Logging/LogInformation.cs) | — |
| [LogNone](../src/Ifx/Logging/LogNone.cs) | — |
| [LogTrace](../src/Ifx/Logging/LogTrace.cs) | — |
| [LogWarning](../src/Ifx/Logging/LogWarning.cs) | — |
| [LogWriter](../src/Ifx/Logging/LogWriter.cs) | `Log`, `LogAsync`, `LogCriticalMessage`, `LogCriticalMessageAsync`, `LogDebugMessage`, `LogDebugMessageAsync`, `LogErrorMessage`, `LogErrorMessageAsync`, `LogInformationMessage`, `LogInformationMessageAsync`, `LogTraceMessage`, `LogTraceMessageAsync`, `LogWarningMessage`, `LogWarningMessageAsync` |

## vc.Ifx.Messaging

| Type | Declared operations |
| --- | --- |
| [IMessage](../src/Ifx/Messaging/IMessage.cs) | — |
| [IMessageBus](../src/Ifx/Messaging/IMessageBus.cs) | `CreateConsumer` |
| [IMessageConsumer](../src/Ifx/Messaging/IMessageConsumer.cs) | `StartAsync`, `StopAsync` |
| [IMessageHandler&lt;in TMessage&gt;](../src/Ifx/Messaging/IMessageHandler.cs) | `HandleAsync` |
| [IMessagePublisher](../src/Ifx/Messaging/IMessagePublisher.cs) | `PublishAsync`, `PublishBatchAsync`, `ScheduleAsync` |
| [MessageBase](../src/Ifx/Messaging/MessageBase.cs) | — |
| [MessageEnvelope](../src/Ifx/Messaging/MessageEnvelope.cs) | `Create` |
| [MessagingOptionsValidationExtensions](../src/Ifx/Messaging/MessagingOptionsValidationExtensions.cs) | `ValidateNotNullOrWhiteSpace` |
| [RetryPolicy](../src/Ifx/Messaging/RetryPolicy.cs) | `ExecuteAsync` |

## vc.Ifx.Messaging.Channels

| Type | Declared operations |
| --- | --- |
| [ChannelMessageBus](../src/Ifx/Messaging/Channels/ChannelMessageBus.cs) | `CreateConsumer`, `PublishAsync`, `PublishBatchAsync`, `ScheduleAsync` |
| [ChannelMessageConsumer&lt;TMessage&gt;](../src/Ifx/Messaging/Channels/ChannelMessageConsumer.cs) | `Dispose`, `StartAsync`, `StopAsync` |
| [ServiceCollectionExtensions](../src/Ifx/Messaging/Channels/ServiceCollectionExtensions.cs) | `AddChannelMessageHandler`, `AddChannelMessaging` |

## vc.Ifx.Messaging.Kafka

| Type | Declared operations |
| --- | --- |
| [KafkaMessageBus](../src/Ifx/Messaging/Kafka/KafkaMessageBus.cs) | `CreateConsumer`, `Dispose`, `PublishAsync`, `PublishBatchAsync`, `ScheduleAsync` |
| [KafkaMessageConsumer&lt;TMessage&gt;](../src/Ifx/Messaging/Kafka/KafkaMessageConsumer.cs) | `DisposeAsync`, `StartAsync`, `StopAsync` |
| [KafkaOptions](../src/Ifx/Messaging/Kafka/KafkaOptions.cs) | `Validate` |
| [KafkaServiceCollectionExtensions](../src/Ifx/Messaging/Kafka/KafkaServiceCollectionExtensions.cs) | `AddKafkaMessageHandler`, `AddKafkaMessaging` |

## vc.Ifx.Messaging.Msmq

| Type | Declared operations |
| --- | --- |
| [MsmqMessageBus](../src/Ifx/Messaging/Msmq/MsmqMessageBus.cs) | `CreateConsumer`, `PublishAsync`, `PublishBatchAsync`, `ScheduleAsync` |
| [MsmqMessageConsumer&lt;TMessage&gt;](../src/Ifx/Messaging/Msmq/MsmqMessageConsumer.cs) | `Dispose`, `StartAsync`, `StopAsync` |
| [MsmqOptions](../src/Ifx/Messaging/Msmq/MsmqOptions.cs) | `Validate` |
| [ServiceCollectionExtensions](../src/Ifx/Messaging/Msmq/ServiceCollectionExtensions.cs) | `AddMsmqMessageHandler`, `AddMsmqMessaging` |

## vc.Ifx.Messaging.Queue

| Type | Declared operations |
| --- | --- |
| [AzureQueueStorageExtensions](../src/Ifx/Messaging/Queue/AzureQueueStorageExtensions.cs) | `AddAzureQueueStorage`, `AddNamedAzureQueueStorage` |
| [AzureQueueStorageOptions](../src/Ifx/Messaging/Queue/AzureQueueStorageOptions.cs) | `CreateClientOptions`, `Validate` |
| [AzureQueueStorageProvider](../src/Ifx/Messaging/Queue/AzureQueueStorageProvider.cs) | `ClearMessages`, `ClearMessagesAsync`, `DeleteMessage`, `DeleteMessageAsync`, `Dispose`, `GetMessageCount`, `GetMessageCountAsync`, `PeekMessages`, `PeekMessagesAsync`, `QueueExists`, `QueueExistsAsync`, `ReceiveMessages`, `ReceiveMessagesAsync`, `SendMessage`, `SendMessageAsync`, `UpdateMessage`, `UpdateMessageAsync`, `UpdateMessageWithReceipt`, `UpdateMessageWithReceiptAsync` |
| [AzureQueueStorageRegistrationExtensions](../src/Ifx/Messaging/Queue/AzureQueueStorageRegistrationExtensions.cs) | `AddQueue` |
| [IQueueStorageProvider](../src/Ifx/Messaging/Queue/IQueueStorageProvider.cs) | `ClearMessages`, `ClearMessagesAsync`, `DeleteMessage`, `DeleteMessageAsync`, `GetMessageCount`, `GetMessageCountAsync`, `PeekMessages`, `PeekMessagesAsync`, `QueueExists`, `QueueExistsAsync`, `ReceiveMessages`, `ReceiveMessagesAsync`, `SendMessage`, `SendMessageAsync`, `UpdateMessage`, `UpdateMessageAsync` |

## vc.Ifx.Messaging.RabbitMQ

| Type | Declared operations |
| --- | --- |
| [RabbitMqChannelFactory](../src/Ifx/Messaging/RabbitMQ/RabbitMqChannelFactory.cs) | `Dispose`, `DisposeAsync` |
| [RabbitMqMessageBus](../src/Ifx/Messaging/RabbitMQ/RabbitMqMessageBus.cs) | `CreateConsumer`, `PublishAsync`, `PublishBatchAsync`, `ScheduleAsync` |
| [RabbitMqMessageConsumer&lt;TMessage&gt;](../src/Ifx/Messaging/RabbitMQ/RabbitMqMessageConsumer.cs) | `Dispose`, `StartAsync`, `StopAsync` |
| [RabbitMqOptions](../src/Ifx/Messaging/RabbitMQ/RabbitMqOptions.cs) | `Validate` |
| [ServiceCollectionExtensions](../src/Ifx/Messaging/RabbitMQ/ServiceCollectionExtensions.cs) | `AddRabbitMqMessageHandler`, `AddRabbitMqMessaging` |

## vc.Ifx.Messaging.ServiceBus

| Type | Declared operations |
| --- | --- |
| [AzureServiceBusMessageBus](../src/Ifx/Messaging/ServiceBus/AzureServiceBusMessageBus.cs) | `CreateConsumer`, `PublishAsync`, `PublishBatchAsync`, `ScheduleAsync` |
| [AzureServiceBusMessageConsumer&lt;TMessage&gt;](../src/Ifx/Messaging/ServiceBus/AzureServiceBusMessageConsumer.cs) | `DisposeAsync`, `StartAsync`, `StopAsync` |
| [AzureServiceBusOptions](../src/Ifx/Messaging/ServiceBus/AzureServiceBusOptions.cs) | `Validate` |
| [ServiceCollectionExtensions](../src/Ifx/Messaging/ServiceBus/ServiceCollectionExtensions.cs) | `AddAzureServiceBusMessageHandler`, `AddAzureServiceBusMessaging` |

## vc.Ifx.Networking

| Type | Declared operations |
| --- | --- |
| [HttpUrl](../src/Ifx/Networking/HttpUrl.cs) | `ToString`, `ToUri`, `TryCreate` |
| [PortNumber](../src/Ifx/Networking/PortNumber.cs) | `IsValid`, `ToString`, `TryCreate` |

## vc.Ifx.Numerics

| Type | Declared operations |
| --- | --- |
| [MathExtensions](../src/Ifx/Numerics/MathExtensions.cs) | `DefaultIfZero`, `IsZero`, `SafeDivide`, `ThrowIfZero`, `TryDivide` |
| [NonNegativeValue&lt;T&gt;](../src/Ifx/Numerics/NonNegativeValue.cs) | `IsValid`, `ToString`, `TryCreate` |
| [Percentage](../src/Ifx/Numerics/Percentage.cs) | `ApplyTo`, `IsValid`, `ToRatio`, `ToString`, `TryCreate` |
| [Percentage&lt;TOwner&gt;](../src/Ifx/Numerics/PercentageOfT.cs) | `Create`, `Equals`, `GetHashCode`, `Parse`, `ToString`, `TryParse` |
| [PositiveQuantity&lt;TOwner&gt;](../src/Ifx/Numerics/PositiveQuantity.cs) | `Create`, `Equals`, `GetHashCode`, `Parse`, `ToString`, `TryParse` |
| [PositiveValue&lt;T&gt;](../src/Ifx/Numerics/PositiveValue.cs) | `IsValid`, `ToString`, `TryCreate` |
| [Ratio](../src/Ifx/Numerics/Ratio.cs) | `ApplyTo`, `IsValid`, `ToPercentage`, `ToString`, `TryCreate` |

## vc.Ifx.Observability.Correlation

| Type | Declared operations |
| --- | --- |
| [CorrelationIdProvider](../src/Ifx/Observability/Correlation/CorrelationIdProvider.cs) | `GenerateNew`, `SetCorrelationId` |
| [ICorrelationIdProvider](../src/Ifx/Observability/Correlation/ICorrelationIdProvider.cs) | `GenerateNew`, `SetCorrelationId` |
| [IRequestIdProvider](../src/Ifx/Observability/Correlation/IRequestIdProvider.cs) | `GenerateNew`, `SetRequestId` |
| [RequestIdProvider](../src/Ifx/Observability/Correlation/RequestIdProvider.cs) | `GenerateNew`, `SetRequestId` |

## vc.Ifx.Pagination

| Type | Declared operations |
| --- | --- |
| [Page&lt;T&gt;](../src/Ifx/Pagination/Page.cs) | — |
| [PageNumber](../src/Ifx/Pagination/PageNumber.cs) | `GetOffset`, `IsValid`, `ToString`, `TryCreate` |
| [PageRequest](../src/Ifx/Pagination/PageRequest.cs) | — |
| [PageSize](../src/Ifx/Pagination/PageSize.cs) | `IsValid`, `ToString`, `TryCreate` |

## vc.Ifx.Pipeline

| Type | Declared operations |
| --- | --- |
| [Correlation](../src/Ifx/Pipeline/Correlation.cs) | — |
| [EndpointResolution](../src/Ifx/Pipeline/EndpointResolution.cs) | — |
| [IEndpointResolver](../src/Ifx/Pipeline/IEndpointResolver.cs) | `Resolve` |
| [IInvoker](../src/Ifx/Pipeline/IInvoker.cs) | `InvokeAsync` |
| [ILocalDispatcher](../src/Ifx/Pipeline/ILocalDispatcher.cs) | `DispatchAsync` |
| [InMemoryServiceRegistry](../src/Ifx/Pipeline/InMemoryServiceRegistry.cs) | `Lookup`, `Register` |
| [IRemoteDispatcher](../src/Ifx/Pipeline/IRemoteDispatcher.cs) | `DispatchAsync` |
| [IRequest&lt;TResponse&gt;](../src/Ifx/Pipeline/IRequest.cs) | — |
| [IRequestHandler&lt;TRequest, TResponse&gt;](../src/Ifx/Pipeline/IRequestHandler.cs) | `HandleAsync` |
| [IServiceRegistry](../src/Ifx/Pipeline/IServiceRegistry.cs) | `Lookup` |
| [KubernetesDnsRegistry](../src/Ifx/Pipeline/KubernetesDnsRegistry.cs) | `Lookup` |
| [PipelineGuard](../src/Ifx/Pipeline/PipelineGuard.cs) | `Adapt`, `Call`, `HttpUri` |
| [PipelineInvoker](../src/Ifx/Pipeline/PipelineInvoker.cs) | `InvokeAsync` |
| [RegistryBasedResolver](../src/Ifx/Pipeline/RegistryBasedResolver.cs) | `Resolve` |
| [ServiceEntry](../src/Ifx/Pipeline/ServiceEntry.cs) | — |

## vc.Ifx.Pipeline.Dispatch

| Type | Declared operations |
| --- | --- |
| [HttpRemoteDispatcher](../src/Ifx/Pipeline/Dispatch/HttpRemoteDispatcher.cs) | `DispatchAsync` |
| [LocalDispatcher](../src/Ifx/Pipeline/Dispatch/LocalDispatcher.cs) | `DispatchAsync` |

## vc.Ifx.Pipeline.Interceptors.Authorization

| Type | Declared operations |
| --- | --- |
| [AuthInterceptor](../src/Ifx/Pipeline/Interceptors/Authorization/AuthInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Pipeline.Interceptors.Caching

| Type | Declared operations |
| --- | --- |
| [CachingInterceptor](../src/Ifx/Pipeline/Interceptors/Caching/CachingInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Pipeline.Interceptors.Logging

| Type | Declared operations |
| --- | --- |
| [LoggingInterceptor](../src/Ifx/Pipeline/Interceptors/Logging/LoggingInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Pipeline.Interceptors.Observability

| Type | Declared operations |
| --- | --- |
| [MetricsInterceptor](../src/Ifx/Pipeline/Interceptors/Observability/MetricsInterceptor.cs) | `InvokeAsync` |
| [TracingInterceptor](../src/Ifx/Pipeline/Interceptors/Observability/TracingInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Pipeline.Interceptors.Resilience

| Type | Declared operations |
| --- | --- |
| [ResilienceInterceptor](../src/Ifx/Pipeline/Interceptors/Resilience/ResilienceInterceptor.cs) | `DefaultPipeline`, `DefaultPolicy`, `InvokeAsync` |

## vc.Ifx.Pipeline.Observability

| Type | Declared operations |
| --- | --- |
| [OpenTelemetryMetrics](../src/Ifx/Pipeline/Observability/OpenTelemetryMetrics.cs) | `IncrementCounter`, `ObserveHistogram` |
| [OpenTelemetryTracer](../src/Ifx/Pipeline/Observability/OpenTelemetryTracer.cs) | `StartSpan` |

## vc.Ifx.Proxy

| Type | Declared operations |
| --- | --- |
| [DefaultProxyPipeline](../src/Ifx/Proxy/DefaultProxyPipeline.cs) | `SendAsync` |
| [IAuthorizationService](../src/Ifx/Proxy/IAuthorizationService.cs) | `AuthorizeAsync` |
| [IProxyErrorClassifier](../src/Ifx/Proxy/IProxyErrorClassifier.cs) | `IsTransient`, `ShouldRetry` |
| [IProxyPipeline](../src/Ifx/Proxy/IProxyPipeline.cs) | `SendAsync` |
| [IProxyTransport](../src/Ifx/Proxy/IProxyTransport.cs) | `SendCoreAsync` |
| [Mode](../src/Ifx/Proxy/Mode.cs) | — |
| [ProxyContext](../src/Ifx/Proxy/ProxyContext.cs) | — |
| [ProxyContractAttribute](../src/Ifx/Proxy/ProxyContractAttribute.cs) | — |
| [ProxyDelegate&lt;T&gt;](../src/Ifx/Proxy/ProxyDelegate.cs) | — |
| [ProxyExtensions](../src/Ifx/Proxy/ProxyExtensions.cs) | `AddProxyPipeline`, `AddProxyTransport` |
| [ProxyHeaders](../src/Ifx/Proxy/ProxyHeaders.cs) | `Set` |
| [ProxyOptions](../src/Ifx/Proxy/ProxyOptions.cs) | — |
| [ProxyResponse&lt;T&gt;](../src/Ifx/Proxy/ProxyResponse.cs) | `Failure`, `Success` |

## vc.Ifx.Proxy.Exceptions

| Type | Declared operations |
| --- | --- |
| [BusinessException](../src/Ifx/Proxy/Exceptions/BusinessException.cs) | — |
| [ProxyCanceledException](../src/Ifx/Proxy/Exceptions/ProxyCanceledException.cs) | — |
| [ProxyException](../src/Ifx/Proxy/Exceptions/ProxyException.cs) | — |
| [ProxyTimeoutException](../src/Ifx/Proxy/Exceptions/ProxyTimeoutException.cs) | — |
| [RetryableTransportException](../src/Ifx/Proxy/Exceptions/RetryableTransportException.cs) | — |
| [TransientProxyException](../src/Ifx/Proxy/Exceptions/TransientProxyException.cs) | — |

## vc.Ifx.Proxy.Http.Transports

| Type | Declared operations |
| --- | --- |
| [HttpProxyTransport](../src/Ifx/Proxy/Http/Transports/HttpProxyTransport.cs) | `SendCoreAsync` |
| [HttpProxyTransportOptions](../src/Ifx/Proxy/Http/Transports/HttpProxyTransportOptions.cs) | `Validate` |

## vc.Ifx.Proxy.Interceptors.Auditing

| Type | Declared operations |
| --- | --- |
| [AuditingInterceptor](../src/Ifx/Proxy/Interceptors/Auditing/AuditingInterceptor.cs) | `InvokeAsync` |
| [AuditingOptions](../src/Ifx/Proxy/Interceptors/Auditing/AuditingOptions.cs) | — |
| [AuditRecord](../src/Ifx/Proxy/Interceptors/Auditing/AuditRecord.cs) | — |
| [IAuditSink](../src/Ifx/Proxy/Interceptors/Auditing/IAuditSink.cs) | `WriteAsync` |
| [LoggingAuditSink](../src/Ifx/Proxy/Interceptors/Auditing/LoggingAuditSink.cs) | `WriteAsync` |
| [NullAuditingInterceptor](../src/Ifx/Proxy/Interceptors/Auditing/NullAuditingInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.Authentication

| Type | Declared operations |
| --- | --- |
| [DefaultTokenProvider](../src/Ifx/Proxy/Interceptors/Authentication/DefaultTokenProvider.cs) | `ExtractClaims`, `GetTokenAsync`, `RefreshTokenAsync`, `ValidateToken`, `ValidateTokenAsync` |
| [ITenantContextProvider](../src/Ifx/Proxy/Interceptors/Authentication/ITenantContextProvider.cs) | `GetTenantContextAsync`, `GetTenantId`, `GetTenantIdAsync`, `ValidateTenantContextAsync` |
| [IUserContextProvider](../src/Ifx/Proxy/Interceptors/Authentication/IUserContextProvider.cs) | `GetCurrentUserAsync`, `GetUserAsync`, `ValidateUserContextAsync` |
| [JwtAuthenticationInterceptor](../src/Ifx/Proxy/Interceptors/Authentication/JwtAuthenticationInterceptor.cs) | `InvokeAsync` |
| [KeyVaultJwtInterceptor](../src/Ifx/Proxy/Interceptors/Authentication/KeyVaultJwtInterceptor.cs) | `InvokeAsync` |
| [KeyVaultJwtOptions](../src/Ifx/Proxy/Interceptors/Authentication/KeyVaultJwtOptions.cs) | `IsValid` |
| [NullTenantContextProvider](../src/Ifx/Proxy/Interceptors/Authentication/NullTenantContextProvider.cs) | `GetTenantContextAsync`, `GetTenantId`, `GetTenantIdAsync`, `ValidateTenantContextAsync` |
| [NullTokenProvider](../src/Ifx/Proxy/Interceptors/Authentication/NullTokenProvider.cs) | `ExtractClaims`, `GetTokenAsync`, `RefreshTokenAsync`, `ValidateToken`, `ValidateTokenAsync` |
| [NullUserContextProvider](../src/Ifx/Proxy/Interceptors/Authentication/NullUserContextProvider.cs) | `GetCurrentUserAsync`, `GetUserAsync`, `ValidateUserContextAsync` |
| [TenantContext](../src/Ifx/Proxy/Interceptors/Authentication/TenantContext.cs) | `GetResourceLimit`, `GetSetting`, `HasFeature` |
| [UserContext](../src/Ifx/Proxy/Interceptors/Authentication/UserContext.cs) | `HasAllRoles`, `HasAnyRole`, `HasPermission`, `HasRole` |

## vc.Ifx.Proxy.Interceptors.Authentication.Jwt

| Type | Declared operations |
| --- | --- |
| [ITokenProvider](../src/Ifx/Proxy/Interceptors/Authentication/Jwt/ITokenProvider.cs) | `ExtractClaims`, `GetTokenAsync`, `RefreshTokenAsync`, `ValidateToken`, `ValidateTokenAsync` |
| [JwtOptions](../src/Ifx/Proxy/Interceptors/Authentication/Jwt/JwtOptions.cs) | `CreateForApiClient`, `CreateForWebApp`, `GetScopeString`, `IsValid` |
| [TokenRequest](../src/Ifx/Proxy/Interceptors/Authentication/Jwt/TokenRequest.cs) | `CreateClientCredentials`, `CreatePasswordCredentials`, `GetScopeString`, `IsValid` |
| [TokenResult](../src/Ifx/Proxy/Interceptors/Authentication/Jwt/TokenResult.cs) | `Failure`, `IsCloseToExpiry`, `Success`, `ToJson`, `ToString`, `UpdateExpiryTime` |

## vc.Ifx.Proxy.Interceptors.Authorization

| Type | Declared operations |
| --- | --- |
| [AuthorizationExtensions](../src/Ifx/Proxy/Interceptors/Authorization/AuthorizationExtensions.cs) | `AddAuthorization`, `AddAuthorizationPolicy`, `AddRoleBasedAuthorization`, `ReplaceAuthorizationPolicy`, `UseDefaultRoleBasedAuthorization` |

## vc.Ifx.Proxy.Interceptors.Authorization.Policies

| Type | Declared operations |
| --- | --- |
| [IAuthorizationPolicy](../src/Ifx/Proxy/Interceptors/Authorization/Policies/IAuthorizationPolicy.cs) | `Evaluate`, `EvaluateAsync` |
| [NullAuthorizationPolicy](../src/Ifx/Proxy/Interceptors/Authorization/Policies/NullAuthorizationPolicy.cs) | `Evaluate`, `EvaluateAsync` |
| [RoleBasedAuthorizationPolicy](../src/Ifx/Proxy/Interceptors/Authorization/Policies/RoleBasedAuthorizationPolicy.cs) | `Evaluate`, `EvaluateAsync` |

## vc.Ifx.Proxy.Interceptors.Authorization.Results

| Type | Declared operations |
| --- | --- |
| [AuthorizationResult](../src/Ifx/Proxy/Interceptors/Authorization/Results/AuthorizationResult.cs) | `Failure`, `Success` |

## vc.Ifx.Proxy.Interceptors.Caching

| Type | Declared operations |
| --- | --- |
| [CachePolicy](../src/Ifx/Proxy/Interceptors/Caching/CachePolicy.cs) | — |
| [CachingExtensions](../src/Ifx/Proxy/Interceptors/Caching/CachingExtensions.cs) | `AddCaching`, `AddDistributedCaching`, `ReplaceCacheKeyProvider`, `ReplaceCachePolicyProvider`, `ReplaceProxyCache`, `UseDefaultCachingProviders` |
| [CachingInterceptor](../src/Ifx/Proxy/Interceptors/Caching/CachingInterceptor.cs) | `InvokeAsync` |
| [CachingInterceptorExtensions](../src/Ifx/Proxy/Interceptors/Caching/CachingInterceptorExtensions.cs) | `AddCachingInterceptor` |
| [CachingOptions](../src/Ifx/Proxy/Interceptors/Caching/CachingOptions.cs) | — |
| [DefaultCacheKeyProvider](../src/Ifx/Proxy/Interceptors/Caching/DefaultCacheKeyProvider.cs) | `GenerateKey` |
| [DefaultCachePolicyProvider](../src/Ifx/Proxy/Interceptors/Caching/DefaultCachePolicyProvider.cs) | `GetExpiration`, `GetPolicy`, `ShouldCache` |
| [DistributedProxyCache](../src/Ifx/Proxy/Interceptors/Caching/DistributedProxyCache.cs) | `ClearAsync`, `ExistsAsync`, `GetAsync`, `RemoveAsync`, `SetAsync`, `StartAsync`, `StopAsync` |
| [DistributedProxyCacheOptions](../src/Ifx/Proxy/Interceptors/Caching/DistributedProxyCacheOptions.cs) | `Validate` |
| [ICacheKeyProvider](../src/Ifx/Proxy/Interceptors/Caching/ICacheKeyProvider.cs) | `GenerateKey` |
| [ICachePolicyProvider](../src/Ifx/Proxy/Interceptors/Caching/ICachePolicyProvider.cs) | `GetExpiration`, `GetPolicy`, `ShouldCache` |
| [IProxyCache](../src/Ifx/Proxy/Interceptors/Caching/IProxyCache.cs) | `ClearAsync`, `ExistsAsync`, `GetAsync`, `RemoveAsync`, `SetAsync` |
| [MemoryProxyCache](../src/Ifx/Proxy/Interceptors/Caching/MemoryProxyCache.cs) | `ClearAsync`, `ExistsAsync`, `GetAsync`, `RemoveAsync`, `SetAsync` |
| [NullCacheKeyProvider](../src/Ifx/Proxy/Interceptors/Caching/NullCacheKeyProvider.cs) | `CanGenerateKey`, `GenerateKey` |
| [NullCachePolicyProvider](../src/Ifx/Proxy/Interceptors/Caching/NullCachePolicyProvider.cs) | `GetExpiration`, `GetPolicy`, `ShouldCache` |
| [NullCachingInterceptor](../src/Ifx/Proxy/Interceptors/Caching/NullCachingInterceptor.cs) | `InvokeAsync` |
| [NullProxyCache](../src/Ifx/Proxy/Interceptors/Caching/NullProxyCache.cs) | `ClearAsync`, `ExistsAsync`, `GetAsync`, `RemoveAsync`, `SetAsync` |
| [RedisProxyCacheExtensions](../src/Ifx/Proxy/Interceptors/Caching/RedisProxyCacheExtensions.cs) | `AddRedisProxyCaching` |

## vc.Ifx.Proxy.Interceptors.Correlation

| Type | Declared operations |
| --- | --- |
| [CorrelationInterceptor](../src/Ifx/Proxy/Interceptors/Correlation/CorrelationInterceptor.cs) | `InvokeAsync` |
| [DefaultCorrelationContext](../src/Ifx/Proxy/Interceptors/Correlation/DefaultCorrelationContext.cs) | `SetCorrelationId` |
| [GuidCorrelationIdGenerator](../src/Ifx/Proxy/Interceptors/Correlation/GuidCorrelationIdGenerator.cs) | `GenerateId` |
| [ICorrelationContext](../src/Ifx/Proxy/Interceptors/Correlation/ICorrelationContext.cs) | `SetCorrelationId` |
| [ICorrelationIdGenerator](../src/Ifx/Proxy/Interceptors/Correlation/ICorrelationIdGenerator.cs) | `GenerateId` |
| [NullCorrelationInterceptor](../src/Ifx/Proxy/Interceptors/Correlation/NullCorrelationInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.Logging

| Type | Declared operations |
| --- | --- |
| [LoggingInterceptor](../src/Ifx/Proxy/Interceptors/Logging/LoggingInterceptor.cs) | `InvokeAsync` |
| [LoggingInterceptorExtensions](../src/Ifx/Proxy/Interceptors/Logging/LoggingInterceptorExtensions.cs) | `AddLoggingInterceptor`, `AddLoggingInterceptors`, `AddTimingInterceptor` |
| [NullLoggingInterceptor](../src/Ifx/Proxy/Interceptors/Logging/NullLoggingInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.Observability

| Type | Declared operations |
| --- | --- |
| [NullTelemetryInterceptor](../src/Ifx/Proxy/Interceptors/Observability/NullTelemetryInterceptor.cs) | `InvokeAsync` |
| [TelemetryInterceptor](../src/Ifx/Proxy/Interceptors/Observability/TelemetryInterceptor.cs) | `InvokeAsync` |
| [TimingInterceptor](../src/Ifx/Proxy/Interceptors/Observability/TimingInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.QueryFiltering

| Type | Declared operations |
| --- | --- |
| [QueryFilterInterceptor](../src/Ifx/Proxy/Interceptors/QueryFiltering/QueryFilterInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.Resilience

| Type | Declared operations |
| --- | --- |
| [NullResilienceInterceptor](../src/Ifx/Proxy/Interceptors/Resilience/NullResilienceInterceptor.cs) | `InvokeAsync` |
| [RateLimiterConfig](../src/Ifx/Proxy/Interceptors/Resilience/RateLimiterConfig.cs) | — |
| [RateLimitingInterceptor](../src/Ifx/Proxy/Interceptors/Resilience/RateLimitingInterceptor.cs) | `Dispose`, `InvokeAsync` |
| [ResilienceInterceptor](../src/Ifx/Proxy/Interceptors/Resilience/ResilienceInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.Resilience

| Type | Declared operations |
| --- | --- |
| [CircuitBreakerInterceptor](../src/Ifx/Proxy/Interceptors/Resilience/CircuitBreakerInterceptor.cs) | `InvokeAsync` |
| [CircuitBreakerState](../src/Ifx/Proxy/Interceptors/Resilience/CircuitBreakerState.cs) | — |
| [NonRetryableTransportException](../src/Ifx/Proxy/Interceptors/Resilience/NonRetryableTransportException.cs) | — |
| [NullRetryInterceptor](../src/Ifx/Proxy/Interceptors/Resilience/NullRetryInterceptor.cs) | `InvokeAsync` |
| [RetryException](../src/Ifx/Proxy/Interceptors/Resilience/RetryException.cs) | — |
| [RetryInterceptor](../src/Ifx/Proxy/Interceptors/Resilience/RetryInterceptor.cs) | `InvokeAsync` |

## vc.Ifx.Proxy.Interceptors.Security

| Type | Declared operations |
| --- | --- |
| [IProxyAuthorizationPolicy](../src/Ifx/Proxy/Interceptors/Security/IProxyAuthorizationPolicy.cs) | `IsAuthorizedAsync` |
| [IProxySecurityEnricher](../src/Ifx/Proxy/Interceptors/Security/IProxySecurityEnricher.cs) | `EnrichAsync` |
| [NullSecurityInterceptor](../src/Ifx/Proxy/Interceptors/Security/NullSecurityInterceptor.cs) | `InvokeAsync` |
| [SecurityInterceptor](../src/Ifx/Proxy/Interceptors/Security/SecurityInterceptor.cs) | `InvokeAsync` |
| [TenantContextEnricher](../src/Ifx/Proxy/Interceptors/Security/TenantContextEnricher.cs) | `EnrichAsync` |
| [UserContextEnricher](../src/Ifx/Proxy/Interceptors/Security/UserContextEnricher.cs) | `EnrichAsync` |

## vc.Ifx.Querying

| Type | Declared operations |
| --- | --- |
| [CursorPage&lt;T&gt;](../src/Ifx/Querying/CursorPage.cs) | — |
| [CursorRequest](../src/Ifx/Querying/CursorRequest.cs) | — |
| [OffsetPageRequest](../src/Ifx/Querying/OffsetPageRequest.cs) | — |
| [PagedResult&lt;T&gt;](../src/Ifx/Querying/PagedResult.cs) | — |
| [QueryFilter&lt;T&gt;](../src/Ifx/Querying/QueryFilter.cs) | — |
| [QueryFilterExtensions](../src/Ifx/Querying/QueryFilterExtensions.cs) | `And`, `Apply`, `ApplyAll`, `Contains`, `ContainsIgnoreCase`, `EndsWith`, `EndsWithIgnoreCase`, `Join`, `Not`, `Or`, `StartsWith`, `StartsWithIgnoreCase` |
| [QueryFilterSchemaValidator](../src/Ifx/Querying/QueryFilterSchemaValidator.cs) | `IsValid`, `Validate` |
| [QuerySpec&lt;T, TResult&gt;](../src/Ifx/Querying/QuerySpecOfTAndTResult.cs) | `Apply`, `ToQueryable` |
| [QuerySpec&lt;T&gt;](../src/Ifx/Querying/QuerySpecOfT.cs) | `AfterCursor`, `And`, `AndIf`, `Apply`, `ApplyFilter`, `ApplySort`, `BuildCursor`, `Distinct`, `For`, `Include`, `Not`, `Or`, `OrderBy`, `OrderByDescending`, `OrIf`, `Page`, `Select`, `SkipItems`, `Sort`, `TakeItems`, `ThenBy`, `ThenByDescending`, `ToCursorPage`, `ToQueryable`, `ToUnpagedQueryable`, `UseKey`, `Where`, `WhereIf` |
| [SortClause](../src/Ifx/Querying/SortClause.cs) | — |
| [SortDirection](../src/Ifx/Querying/SortDirection.cs) | — |
| [SortSpec&lt;T&gt;](../src/Ifx/Querying/SortSpec.cs) | `OrderBy`, `ThenBy` |

## vc.Ifx.Querying.EntityFrameworkCore.Filtering

| Type | Declared operations |
| --- | --- |
| [EfFilterExecutionStrategy](../src/Ifx/Querying/EntityFrameworkCore/Filtering/EfFilterExecutionStrategy.cs) | `Apply` |

## vc.Ifx.Querying.EntityFrameworkCore.Filtering.Identification

| Type | Declared operations |
| --- | --- |
| [EntityIdentifierBuilderExtensions](../src/Ifx/Querying/EntityFrameworkCore/Filtering/Identification/EntityIdentifierBuilderExtensions.cs) | `UseEntityId` |
| [EntityIdentifierValueConverter&lt;TEntity, TKey&gt;](../src/Ifx/Querying/EntityFrameworkCore/Filtering/Identification/EntityIdentifierValueConverter.cs) | — |

## vc.Ifx.Querying.EntityFrameworkCore.Filtering.Pagination

| Type | Declared operations |
| --- | --- |
| [PageExtensions](../src/Ifx/Querying/EntityFrameworkCore/Filtering/Pagination/PageExtensions.cs) | `ToPageAsync`, `ToPageWithTokenAsync` |

## vc.Ifx.Querying.EntityFrameworkCore.Specifications

| Type | Declared operations |
| --- | --- |
| [QuerySpecAggregates](../src/Ifx/Querying/EntityFrameworkCore/Specifications/QuerySpecAggregates.cs) | `AverageAsync`, `MaxAsync`, `MinAsync`, `SumAsync` |
| [QuerySpecEfCoreExtensions](../src/Ifx/Querying/EntityFrameworkCore/Specifications/QuerySpecEfCoreExtensions.cs) | `AnyAsync`, `AsNoTracking`, `AsSplitQuery`, `AsTracking`, `CountAsync`, `FirstOrDefaultAsync`, `SingleOrDefaultAsync`, `TagWith`, `ToCursorPageAsync`, `ToListAsync`, `ToPagedResultAsync`, `WhereLike`, `WithIncludes` |

## vc.Ifx.Querying.Serialization

| Type | Declared operations |
| --- | --- |
| [CompositeFilter](../src/Ifx/Querying/Serialization/CompositeFilter.cs) | — |
| [PropertyFilter](../src/Ifx/Querying/Serialization/PropertyFilter.cs) | — |
| [QueryFilterRehydrator](../src/Ifx/Querying/Serialization/QueryFilterRehydrator.cs) | `ToQueryFilter` |
| [QueryFilterSchema](../src/Ifx/Querying/Serialization/QueryFilterSchema.cs) | `SaveToFile` |
| [QueryFilterSerializer](../src/Ifx/Querying/Serialization/QueryFilterSerializer.cs) | `Deserialize`, `Serialize` |
| [SerializedFilterNode](../src/Ifx/Querying/Serialization/SerializedFilterNode.cs) | — |

## vc.Ifx.Reflection

| Type | Declared operations |
| --- | --- |
| [ReflectionExtensions](../src/Ifx/Reflection/ReflectionExtensions.cs) | `ImplementsInterface`, `InvokeMethod`, `NameOfCallingClass`, `TypeOfCallingClass` |

## vc.Ifx.Roslyn.Generators.Attributes

| Type | Declared operations |
| --- | --- |
| [GenerateEndpointAttribute](../src/Ifx.Roslyn.Generators/Attributes/GenerateEndpointAttribute.cs) | — |
| [GenerateEnumerationAttribute](../src/Ifx.Roslyn.Generators/Attributes/GenerateEnumerationAttribute.cs) | — |
| [GenerateInterceptorsAttribute](../src/Ifx.Roslyn.Generators/Attributes/GenerateInterceptorsAttribute.cs) | — |
| [GenerateMapperAttribute](../src/Ifx.Roslyn.Generators/Attributes/GenerateMapperAttribute.cs) | — |
| [MapFromAttribute](../src/Ifx.Roslyn.Generators/Attributes/MapFromAttribute.cs) | — |
| [MapIgnoreAttribute](../src/Ifx.Roslyn.Generators/Attributes/MapIgnoreAttribute.cs) | — |

## vc.Ifx.Secrets

| Type | Declared operations |
| --- | --- |
| [ISecretProvider](../src/Ifx/Secrets/ISecretProvider.cs) | `GetAsync`, `GetMultipleAsync` |
| [KeyVaultOptions](../src/Ifx/Secrets/KeyVaultOptions.cs) | — |
| [NullSecretProvider](../src/Ifx/Secrets/NullSecretProvider.cs) | `GetAsync` |
| [Secret](../src/Ifx/Secrets/Secret.cs) | `Reveal`, `ToString` |
| [SecretJsonConverter](../src/Ifx/Secrets/SecretJsonConverter.cs) | `Read`, `Write` |
| [SecretOptions](../src/Ifx/Secrets/SecretOptions.cs) | — |
| [SecretServiceCollectionExtensions](../src/Ifx/Secrets/SecretServiceCollectionExtensions.cs) | `AddNullSecrets`, `AddSecrets` |

## vc.Ifx.Secrets.Azure.KeyVault

| Type | Declared operations |
| --- | --- |
| [KeyVaultSecretProvider](../src/Ifx/Secrets/Azure/KeyVault/KeyVaultSecretProvider.cs) | `GetAsync`, `GetMultipleAsync` |

## vc.Ifx.Secrets.Local

| Type | Declared operations |
| --- | --- |
| [LocalSecretProvider](../src/Ifx/Secrets/Local/LocalSecretProvider.cs) | `GetAsync` |

## vc.Ifx.Storage

| Type | Declared operations |
| --- | --- |
| [IObjectStorageProvider](../src/Ifx/Storage/IObjectStorageProvider.cs) | `DeleteAsync`, `GetMetadataAsync`, `ListAsync`, `OpenReadAsync`, `WriteAsync` |
| [IStorageProvider](../src/Ifx/Storage/IStorageProvider.cs) | `CreateDirectoryAsync`, `DeleteDirectoryAsync`, `DeleteFileAsync`, `DirectoryExistsAsync`, `EnumerateFilesAsync`, `FileExistsAsync`, `GetDirectoriesAsync`, `GetDirectoryName`, `GetFileName`, `GetFilesAsync`, `GetFullPath`, `ReadAllBytesAsync`, `ReadAllTextAsync`, `WriteAllBytesAsync`, `WriteAllTextAsync` |
| [StorageCapabilities](../src/Ifx/Storage/StorageCapabilities.cs) | — |
| [StorageComponent](../src/Ifx/Storage/StorageComponent.cs) | `CreateDirectory`, `CreateDirectoryAsync`, `DeleteDirectory`, `DeleteDirectoryAsync`, `DeleteFile`, `DeleteFileAsync`, `DirectoryExists`, `EnumerateFilesAsync`, `FileExists`, `GetDirectories`, `GetDirectoryName`, `GetFileName`, `GetFiles`, `GetFullPath`, `ReadAllBytes`, `ReadAllBytesAsync`, `ReadAllText`, `ReadAllTextAsync`, `WriteAllBytes`, `WriteAllBytesAsync`, `WriteAllText`, `WriteAllTextAsync` |
| [StorageExtensions](../src/Ifx/Storage/StorageExtensions.cs) | `AddLocalStorage`, `AddNamedLocalStorage` |
| [StorageFactoryOptions](../src/Ifx/Storage/StorageFactoryOptions.cs) | `RegisterImplementation`, `Validate` |
| [StorageImplementation](../src/Ifx/Storage/StorageImplementation.cs) | — |
| [StorageListRequest](../src/Ifx/Storage/StorageListRequest.cs) | — |
| [StorageObjectMetadata](../src/Ifx/Storage/StorageObjectMetadata.cs) | — |
| [StorageObjectRequest](../src/Ifx/Storage/StorageObjectRequest.cs) | — |
| [StorageRegistrationBuilder](../src/Ifx/Storage/StorageRegistrationBuilder.cs) | `AddLocal` |
| [StorageWriteRequest](../src/Ifx/Storage/StorageWriteRequest.cs) | — |

## vc.Ifx.Storage.Blob

| Type | Declared operations |
| --- | --- |
| [AzureBlobStorageExtensions](../src/Ifx/Storage/Blob/AzureBlobStorageExtensions.cs) | `AddAzureBlobStorage`, `AddNamedAzureBlobStorage` |
| [AzureBlobStorageOptions](../src/Ifx/Storage/Blob/AzureBlobStorageOptions.cs) | `Validate` |
| [AzureBlobStorageProvider](../src/Ifx/Storage/Blob/AzureBlobStorageProvider.cs) | `CreateDirectoryAsync`, `DeleteAsync`, `DeleteDirectoryAsync`, `DeleteFileAsync`, `DirectoryExistsAsync`, `Dispose`, `EnumerateFilesAsync`, `FileExistsAsync`, `GetDirectoriesAsync`, `GetDirectoryName`, `GetFileName`, `GetFilesAsync`, `GetFullPath`, `GetMetadataAsync`, `ListAsync`, `OpenReadAsync`, `ReadAllBytesAsync`, `ReadAllTextAsync`, `WriteAllBytesAsync`, `WriteAllTextAsync`, `WriteAsync` |
| [AzureBlobStorageRegistrationExtensions](../src/Ifx/Storage/Blob/AzureBlobStorageRegistrationExtensions.cs) | `AddBlob` |

## vc.Ifx.Storage.Ftp

| Type | Declared operations |
| --- | --- |
| [FtpStorageExtensions](../src/Ifx/Storage/Ftp/FtpStorageExtensions.cs) | `AddFtpStorage`, `AddNamedFtpStorage` |
| [FtpStorageOptions](../src/Ifx/Storage/Ftp/FtpStorageOptions.cs) | `Validate` |
| [FtpStorageProvider](../src/Ifx/Storage/Ftp/FtpStorageProvider.cs) | `CreateDirectoryAsync`, `DeleteAsync`, `DeleteDirectoryAsync`, `DeleteFileAsync`, `DirectoryExistsAsync`, `Dispose`, `EnumerateFilesAsync`, `FileExistsAsync`, `GetDirectoriesAsync`, `GetDirectoryName`, `GetFileName`, `GetFilesAsync`, `GetFullPath`, `GetMetadataAsync`, `ListAsync`, `OpenReadAsync`, `ReadAllBytesAsync`, `ReadAllTextAsync`, `WriteAllBytesAsync`, `WriteAllTextAsync`, `WriteAsync` |
| [FtpStorageRegistrationExtensions](../src/Ifx/Storage/Ftp/FtpStorageRegistrationExtensions.cs) | `AddFtp` |

## vc.Ifx.Storage.Local

| Type | Declared operations |
| --- | --- |
| [LocalStorageOptions](../src/Ifx/Storage/Local/LocalStorageOptions.cs) | `Validate` |
| [LocalStorageProvider](../src/Ifx/Storage/Local/LocalStorageProvider.cs) | `CreateDirectory`, `CreateDirectoryAsync`, `DeleteAsync`, `DeleteDirectory`, `DeleteDirectoryAsync`, `DeleteFile`, `DeleteFileAsync`, `DirectoryExists`, `DirectoryExistsAsync`, `EnumerateFilesAsync`, `FileExists`, `FileExistsAsync`, `GetDirectories`, `GetDirectoriesAsync`, `GetDirectoryName`, `GetFileName`, `GetFiles`, `GetFilesAsync`, `GetFullPath`, `GetMetadataAsync`, `ListAsync`, `OpenReadAsync`, `ReadAllBytes`, `ReadAllBytesAsync`, `ReadAllText`, `ReadAllTextAsync`, `WriteAllBytes`, `WriteAllBytesAsync`, `WriteAllText`, `WriteAllTextAsync`, `WriteAsync` |

## vc.Ifx.Storage.S3

| Type | Declared operations |
| --- | --- |
| [S3StorageExtensions](../src/Ifx/Storage/S3/S3StorageExtensions.cs) | `AddNamedS3ObjectStorage`, `AddS3ObjectStorage` |
| [S3StorageOptions](../src/Ifx/Storage/S3/S3StorageOptions.cs) | `Validate` |
| [S3StorageProvider](../src/Ifx/Storage/S3/S3StorageProvider.cs) | `DeleteAsync`, `GetMetadataAsync`, `ListAsync`, `OpenReadAsync`, `WriteAsync` |

## vc.Ifx.Storage.Sqlite

| Type | Declared operations |
| --- | --- |
| [RecordRevision](../src/Ifx/Storage/Sqlite/RecordRevision.cs) | — |
| [SqliteRevisionStore](../src/Ifx/Storage/Sqlite/SqliteRevisionStore.cs) | `AdvanceFence`, `Commit`, `CommitIfCurrent`, `ConfirmPublication`, `Initialize`, `NextPublication`, `Read`, `ReadFence`, `ReadHistory`, `ReadPublicationRevision`, `Receipt` |

## vc.Ifx.Storage.Table

| Type | Declared operations |
| --- | --- |
| [AzureTableStorageExtensions](../src/Ifx/Storage/Table/AzureTableStorageExtensions.cs) | `AddAzureTableStorage`, `AddNamedAzureTableStorage` |
| [AzureTableStorageOptions](../src/Ifx/Storage/Table/AzureTableStorageOptions.cs) | `CreateClientOptions`, `Validate` |
| [AzureTableStorageProvider](../src/Ifx/Storage/Table/AzureTableStorageProvider.cs) | `AddEntity`, `AddEntityAsync`, `DeleteEntity`, `DeleteEntityAsync`, `EnumerateEntitiesAsync`, `GetEntitiesByPartitionKey`, `GetEntitiesByPartitionKeyAsync`, `GetEntity`, `GetEntityAsync`, `QueryEntities`, `QueryEntitiesAsync`, `SubmitBatch`, `SubmitBatchAsync`, `TableExists`, `TableExistsAsync`, `UpdateEntity`, `UpdateEntityAsync`, `UpsertEntity`, `UpsertEntityAsync` |
| [AzureTableStorageRegistrationExtensions](../src/Ifx/Storage/Table/AzureTableStorageRegistrationExtensions.cs) | `AddTable` |
| [ITableStorageProvider](../src/Ifx/Storage/Table/ITableStorageProvider.cs) | `AddEntity`, `AddEntityAsync`, `DeleteEntity`, `DeleteEntityAsync`, `EnumerateEntitiesAsync`, `GetEntitiesByPartitionKey`, `GetEntitiesByPartitionKeyAsync`, `GetEntity`, `GetEntityAsync`, `QueryEntities`, `QueryEntitiesAsync`, `SubmitBatch`, `SubmitBatchAsync`, `TableExists`, `TableExistsAsync`, `UpdateEntity`, `UpdateEntityAsync`, `UpsertEntity`, `UpsertEntityAsync` |

## vc.Ifx.Temporal

| Type | Declared operations |
| --- | --- |
| [DateRange](../src/Ifx/Temporal/DateRange.cs) | `Contains`, `Overlaps`, `ToString` |
| [DateTimeExtensions](../src/Ifx/Temporal/DateTimeExtensions.cs) | `GetDateOnly`, `GetPreviousWeekday`, `GetProceedingWeekday`, `GetStartOfWeek`, `IsWeekday`, `IsWeekend` |
| [DateTimeRange](../src/Ifx/Temporal/DateTimeRange.cs) | `Contains`, `Deconstruct`, `IsCurrent`, `IsFuture`, `IsPast`, `Overlaps` |
| [IClock](../src/Ifx/Temporal/IClock.cs) | — |
| [Month](../src/Ifx/Temporal/Month.cs) | `ToString` |
| [MonthExtensions](../src/Ifx/Temporal/MonthExtensions.cs) | `GetQuarter`, `IsInQuarter`, `IsSummerMonth`, `Next`, `Previous`, `ToMonth` |
| [Months](../src/Ifx/Temporal/Months.cs) | `FromName`, `FromOrdinal` |
| [UtcTimestamp](../src/Ifx/Temporal/UtcTimestamp.cs) | `Add`, `Now`, `ToString` |

## vc.Ifx.Text

| Type | Declared operations |
| --- | --- |
| [Code&lt;TOwner&gt;](../src/Ifx/Text/Code.cs) | `Create`, `Equals`, `GetHashCode`, `Parse`, `ToString`, `TryParse` |
| [NonEmptyText](../src/Ifx/Text/NonEmptyText.cs) | `ToString`, `TryCreate` |
| [NonEmptyText&lt;TOwner&gt;](../src/Ifx/Text/NonEmptyTextOfT.cs) | `Create`, `Equals`, `GetHashCode`, `Parse`, `ToString`, `TryParse` |

## vc.Ifx.Transport.Grpc.Dispatch

| Type | Declared operations |
| --- | --- |
| [GenericGrpcClient](../src/Ifx/Transport/Grpc/Dispatch/GenericGrpcClient.cs) | `InvokeAsync` |
| [GrpcRemoteDispatcher](../src/Ifx/Transport/Grpc/Dispatch/GrpcRemoteDispatcher.cs) | `DispatchAsync` |

## vc.Ifx.Validation

| Type | Declared operations |
| --- | --- |
| [IAsyncValidator&lt;in T&gt;](../src/Ifx/Validation/IAsyncValidator.cs) | `ValidateAsync` |
| [IValidator&lt;in T&gt;](../src/Ifx/Validation/IValidator.cs) | `Validate` |
| [ValidationFailure](../src/Ifx/Validation/ValidationFailure.cs) | — |
| [ValidationPipeline&lt;T&gt;](../src/Ifx/Validation/ValidationPipeline.cs) | `Validate` |
| [ValidationResult](../src/Ifx/Validation/ValidationResult.cs) | — |

## vc.Ifx.Validation.RulesEngine

| Type | Declared operations |
| --- | --- |
| [JsonRuleSpecification&lt;T&gt;](../src/Ifx/Validation/RulesEngine/JsonRuleSpecification.cs) | `ApplyTo`, `FromJson`, `ValidateAsync` |
