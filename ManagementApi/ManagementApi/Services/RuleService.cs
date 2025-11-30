using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class RuleService
{
    private readonly IRuleRepository _ruleRepository;
    private readonly IRuleProducer _ruleProducer;

    public RuleService(IRuleRepository ruleRepository, IRuleProducer ruleProducer)
    {
        _ruleRepository = ruleRepository;
        _ruleProducer = ruleProducer;
    }

    public async Task CreateOrUpdateRuleAsync(RuleDto ruleDto)
    {
        // Si el RuleId no es nulo y es mayor que 0, es una actualización.
        bool isUpdate = ruleDto.RuleId.HasValue && ruleDto.RuleId.Value > 0;
        var operation = isUpdate ? "u" : "c";

        if (!isUpdate) // Creación
        {
            var newRule = new Regla
            {
                // Mapear desde DTO
                NombreRegla = ruleDto.Name,
                VehiculoId = ruleDto.VehiculoId,
                TipoEvento = ruleDto.EventType,
                Condicion = ruleDto.Condition,
                Acciones = ruleDto.ActionCommand,
                Activa = ruleDto.IsActive,
                UltimaSincronizacionKafka = DateTime.UtcNow
            };
            await _ruleRepository.AddAsync(newRule);
        }
        else
        {
            var existingRule = await _ruleRepository.GetByIdAsync(ruleDto.RuleId.Value);
            if (existingRule == null)
            {
                throw new KeyNotFoundException($"No se encontró la regla con ID {ruleDto.RuleId.Value} para actualizar.");
            }
            // Mapear y actualizar propiedades de existingRule
            existingRule.NombreRegla = ruleDto.Name;
            existingRule.VehiculoId = ruleDto.VehiculoId;
            existingRule.TipoEvento = ruleDto.EventType;
            existingRule.Condicion = ruleDto.Condition;
            existingRule.Acciones = ruleDto.ActionCommand;
            existingRule.Activa = ruleDto.IsActive;
            existingRule.UltimaSincronizacionKafka = DateTime.UtcNow;
            await _ruleRepository.UpdateAsync(existingRule);
        }

        // Finalmente, publicar el evento en Kafka
        await _ruleProducer.ProduceRuleChangeAsync(operation, ruleDto);
    }
}