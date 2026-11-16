using System.Collections;
using UnityEngine;

public class ProductionSystem : MonoBehaviour
{
    [SerializeField] private GameConfig _config;
    [SerializeField] private ResourceManager _resources;
    [SerializeField] private UnitRegistry _registry;
    [SerializeField] private ModifierSystem _modifiers;

    void Start()
    {
        StartCoroutine(ProduceRoutine());
    }

    private IEnumerator ProduceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_config.ProductionTickSeconds);

            int peasants = _registry.GetAliveUnits(UnitType.Peasant).Count;
            if (peasants > 0)
            {
                float mult = _modifiers != null ? _modifiers.GetMultiplier(ModifierType.ProductionMultiplier) : 1f;
                int amount = Mathf.RoundToInt(peasants * _config.ProductionPerPeasantPerTick * mult);
                _resources.AddWheat(amount);
            }
        }
    }
}