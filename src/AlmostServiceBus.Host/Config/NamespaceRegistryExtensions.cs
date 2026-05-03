using System.Xml;
using System.Text.Json;
using AlmostServiceBus.Core.Broker;

namespace AlmostServiceBus.Host.Config;

internal static class NamespaceRegistryExtensions
{
    private const string CONFIG_PATH = "ServiceBus_Emulator/ConfigFiles/Config.json";

    internal static void LoadConfigFile(this NamespaceRegistry registry)
    {
        if (!File.Exists(CONFIG_PATH))
        {
            return;
        }

        ConfigRoot? configRoot = null;
        try
        {
            configRoot = JsonSerializer.Deserialize<ConfigRoot>(File.ReadAllText(CONFIG_PATH));
        }
        catch(Exception ex)
        {
            Console.Error.WriteLine($"[CONFIG] Error occurred while loading config file: {ex.Message}");
            return;
        }

        if (configRoot?.UserConfig is null) return;

        foreach (var nsConfig in configRoot.UserConfig.Namespaces)
        {
            var ns = registry.GetOrCreate(nsConfig.Name);

            if (nsConfig.Queues is not null)
            {
                foreach (var queueConfig in nsConfig.Queues)
                {
                    var queue = ns.CreateQueue(queueConfig.Name);
                    ApplyQueueProperties(queue, queueConfig.Properties);
                }
            }

            if (nsConfig.Topics is not null)
            {
                foreach (var topicConfig in nsConfig.Topics)
                {
                    var topic = ns.CreateTopic(topicConfig.Name);
                    ApplyTopicProperties(topic, topicConfig.Properties);

                    if (topicConfig.Subscriptions is not null)
                    {
                        foreach (var subConfig in topicConfig.Subscriptions)
                        {
                            var sub = ns.CreateSubscription(topicConfig.Name, subConfig.Name, subConfig.Properties?.ForwardTo);
                            ApplySubscriptionProperties(sub, subConfig.Properties);

                            if (subConfig.Rules is not null)
                            {
                                foreach (var ruleConfig in subConfig.Rules)
                                {
                                    var rule = CreateRule(ruleConfig);
                                    sub.AddOrUpdateRule(rule);
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.Error.WriteLine($"[CONFIG] Loaded configuration from {CONFIG_PATH}");
    }

    private static void ApplyQueueProperties(QueueEntity queue, QueueProperties? props)
    {
        if (props is null) return;

        if (props.LockDuration is not null)
        {
            var ts = ParseTimeSpan(props.LockDuration);
            if (ts.HasValue) queue.LockDuration = ts.Value;
        }
        if (props.MaxDeliveryCount.HasValue) queue.MaxDeliveryCount = props.MaxDeliveryCount.Value;
        if (props.RequiresSession.HasValue) queue.RequiresSession = props.RequiresSession.Value;
        if (props.DeadLetteringOnMessageExpiration.HasValue) queue.DeadLetteringOnMessageExpiration = props.DeadLetteringOnMessageExpiration.Value;
        if (props.DefaultMessageTimeToLive is not null)
        {
            var ts = ParseTimeSpan(props.DefaultMessageTimeToLive);
            if (ts.HasValue) queue.DefaultMessageTimeToLive = ts.Value;
        }
        if (props.ForwardTo is not null) queue.ForwardTo = props.ForwardTo;
        if (props.ForwardDeadLetteredMessagesTo is not null) queue.ForwardDeadLetteredMessagesTo = props.ForwardDeadLetteredMessagesTo;
        if (props.RequiresDuplicateDetection.HasValue) queue.RequiresDuplicateDetection = props.RequiresDuplicateDetection.Value;
        if (props.DuplicateDetectionHistoryTimeWindow is not null)
        {
            var ts = ParseTimeSpan(props.DuplicateDetectionHistoryTimeWindow);
            if (ts.HasValue) queue.DuplicateDetectionHistoryTimeWindow = ts.Value;
        }
    }

    private static void ApplyTopicProperties(TopicEntity topic, TopicProperties? props)
    {
        if (props is null) return;

        if (props.DefaultMessageTimeToLive is not null)
        {
            var ts = ParseTimeSpan(props.DefaultMessageTimeToLive);
            if (ts.HasValue) topic.DefaultMessageTimeToLive = ts.Value;
        }
        if (props.RequiresDuplicateDetection.HasValue) topic.RequiresDuplicateDetection = props.RequiresDuplicateDetection.Value;
        if (props.DuplicateDetectionHistoryTimeWindow is not null)
        {
            var ts = ParseTimeSpan(props.DuplicateDetectionHistoryTimeWindow);
            if (ts.HasValue) topic.DuplicateDetectionHistoryTimeWindow = ts.Value;
        }
    }

    private static void ApplySubscriptionProperties(SubscriptionEntity sub, SubscriptionProperties? props)
    {
        if (props is null) return;

        if (props.LockDuration is not null)
        {
            var ts = ParseTimeSpan(props.LockDuration);
            if (ts.HasValue) sub.LockDuration = ts.Value;
        }
        if (props.MaxDeliveryCount.HasValue) sub.MaxDeliveryCount = props.MaxDeliveryCount.Value;
        if (props.RequiresSession.HasValue) sub.RequiresSession = props.RequiresSession.Value;
        if (props.DeadLetteringOnMessageExpiration.HasValue) sub.DeadLetteringOnMessageExpiration = props.DeadLetteringOnMessageExpiration.Value;
        if (props.DefaultMessageTimeToLive is not null)
        {
            var ts = ParseTimeSpan(props.DefaultMessageTimeToLive);
            if (ts.HasValue) sub.DefaultMessageTimeToLive = ts.Value;
        }
        if (props.ForwardDeadLetteredMessagesTo is not null) sub.Queue.ForwardDeadLetteredMessagesTo = props.ForwardDeadLetteredMessagesTo;
    }

    private static RuleEntity CreateRule(RuleConfig ruleConfig)
    {
        var rule = new RuleEntity { Name = ruleConfig.Name };

        if (ruleConfig.Properties is not null)
        {
            rule.FilterType = ruleConfig.Properties.FilterType switch
            {
                "SqlFilter" => FilterType.SqlFilter,
                "CorrelationFilter" => FilterType.CorrelationFilter,
                "FalseFilter" => FilterType.FalseFilter,
                _ => FilterType.TrueFilter
            };

            if (ruleConfig.Properties.SqlFilter is not null)
            {
                rule.SqlExpression = ruleConfig.Properties.SqlFilter.SqlExpression;
            }

            if (ruleConfig.Properties.CorrelationFilter is not null)
            {
                var cf = ruleConfig.Properties.CorrelationFilter;
                rule.CorrelationId = cf.CorrelationId;
                rule.Subject = cf.Label;
                rule.To = cf.To;
                rule.ReplyTo = cf.ReplyTo;
                rule.SessionId = cf.SessionId;
                rule.ContentType = cf.ContentType;
                if (cf.Properties is not null)
                {
                    rule.CorrelationFilterProperties = cf.Properties.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value);
                }
            }

            if (ruleConfig?.Properties.Action is not null)
            {
                rule.ActionExpression = ruleConfig.Properties.Action.SqlExpression;
            }
        }

        return rule;
    }

    private static TimeSpan? ParseTimeSpan(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        try
        {
            return XmlConvert.ToTimeSpan(value);
        }
        catch
        {
            if (TimeSpan.TryParse(value, out var result))
                return result;
            return null;
        }
    }
}
