using System.Collections;
using UnityEngine;

public class ConsumptionSystem : MonoBehaviour
{
    [SerializeField] private GameConfig _config;
    [SerializeField] private ResourceManager _resources;
    [SerializeField] private UnitRegistry _registry;
    [SerializeField] private ModifierSystem _modifiers;

    void Start()
    {
        StartCoroutine(ConsumeRoutine());
    }

    private IEnumerator ConsumeRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_config.ConsumptionTickSeconds);

            var warriors = _registry.GetAliveUnits(UnitType.Warrior);
            float consMult = _modifiers != null ? _modifiers.GetMultiplier(ModifierType.ConsumptionMultiplier) : 1f;

            foreach (var w in warriors)
            {
                if (w.IsDead) 
                    continue;
                int consumed = w.TickConsumption(_resources.Wheat);
                if (consumed > 0)
                    _resources.TrySpend(consumed);
            }
        }
    }
}
