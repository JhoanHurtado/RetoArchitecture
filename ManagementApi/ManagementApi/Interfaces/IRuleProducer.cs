using ManagementApi.DTOs;

namespace ManagementApi.Interfaces
{
    public interface IRuleProducer
    {
        Task ProduceRuleChangeAsync(string operation, RuleDto rule);
    }

}