using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CircuitSpawner : Singleton<CircuitSpawner>
{
    private static readonly HashSet<ulong> _takedIds = new();

    [SerializeField] private SerializableDictionary<CircuitComponentCode, CircuitComponent> _circuitComponentPrefabs;

    public static void SpawnCircuitComponent(CircuitData data, Vector2 position)
    {
        var prefab = Instance._circuitComponentPrefabs.Dictionary[data.ComponentCode];

        var circuitComponent = Instantiate(prefab, position, Quaternion.identity);
        circuitComponent.Initialize(data, GetId());
    }

    private static ulong GetId()
    {
        var id = IdGenerator.GenerateRandom64();

        while (!_takedIds.Add(id))
            id = IdGenerator.GenerateRandom64();

        return id;
    }
}