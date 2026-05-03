#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
namespace AlmostServiceBus.Host.Config;
using System.Collections.Generic;

public class ConfigRoot
{
    public UserConfig UserConfig { get; set; }
}

public class UserConfig
{
    public List<NamespaceConfig> Namespaces { get; set; }
}

public class NamespaceConfig
{
    public string Name { get; set; }
    public List<QueueConfig>? Queues { get; set; }
    public List<TopicConfig>? Topics { get; set; }
}

public class QueueConfig
{
    public string Name { get; set; }
    public QueueProperties? Properties { get; set; }
}

public class QueueProperties
{
    public bool? DeadLetteringOnMessageExpiration { get; set; }
    public string? DefaultMessageTimeToLive { get; set; }
    public string? DuplicateDetectionHistoryTimeWindow { get; set; }
    public string? ForwardDeadLetteredMessagesTo { get; set; }
    public string? ForwardTo { get; set; }
    public string? LockDuration { get; set; }
    public int? MaxDeliveryCount { get; set; }
    public bool? RequiresDuplicateDetection { get; set; }
    public bool? RequiresSession { get; set; }
}

public class TopicConfig
{
    public string Name { get; set; }
    public TopicProperties? Properties { get; set; }
    public List<SubscriptionConfig>? Subscriptions { get; set; }
}

public class TopicProperties
{
    public string? DefaultMessageTimeToLive { get; set; }
    public string? DuplicateDetectionHistoryTimeWindow { get; set; }
    public bool? RequiresDuplicateDetection { get; set; }
}

public class SubscriptionConfig
{
    public string Name { get; set; }
    public SubscriptionProperties? Properties { get; set; }
    public List<RuleConfig>? Rules { get; set; }
}

public class SubscriptionProperties
{
    public bool? DeadLetteringOnMessageExpiration { get; set; }
    public string? DefaultMessageTimeToLive { get; set; }
    public string? LockDuration { get; set; }
    public int? MaxDeliveryCount { get; set; }
    public string? ForwardDeadLetteredMessagesTo { get; set; }
    public string? ForwardTo { get; set; }
    public bool? RequiresSession { get; set; }
}

public class RuleConfig
{
    public string Name { get; set; }
    public RuleProperties? Properties { get; set; }
}

public class RuleProperties
{
    public string FilterType { get; set; }
    public CorrelationFilter? CorrelationFilter { get; set; }
    public SqlFilter? SqlFilter { get; set; }
    public RuleAction? Action { get; set; }
}

public class CorrelationFilter
{
    public string ContentType { get; set; }
    public string CorrelationId { get; set; }
    public string Label { get; set; }
    public string MessageId { get; set; }
    public string ReplyTo { get; set; }
    public string ReplyToSessionId { get; set; }
    public string SessionId { get; set; }
    public string To { get; set; }
    public Dictionary<string, string>? Properties { get; set; }
}

public class SqlFilter
{
    public string SqlExpression { get; set; }
}

public class RuleAction
{
    public string SqlExpression { get; set; }
}

public class Logging
{
    public string Type { get; set; }
}