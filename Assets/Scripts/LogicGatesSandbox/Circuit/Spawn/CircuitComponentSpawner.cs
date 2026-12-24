using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CircuitComponentSpawner : Singleton<CircuitComponentSpawner>
{
    [SerializeField] private CircuitComponent _doubleInputGatePrefab;
    [SerializeField] private SerializableDictionary<CircuitComponentCode, CircuitComponent> _circuitComponentPrefabs;
    private static readonly HashSet<ulong> _takedIds = new();

    public static void Spawn(CircuitComponentCode code, Vector2 position)
    {
        var prefab = Instance.GetPrefab(code);

        var circuitComponent = Instantiate(prefab, position, Quaternion.identity);
        circuitComponent.Initialize(code, GetId());
    }

    private CircuitComponent GetPrefab(CircuitComponentCode code)
    {
        if (IsDoubleInputGate(code))
            return _doubleInputGatePrefab;

        return _circuitComponentPrefabs.Dictionary[code];
    }

    private static bool IsDoubleInputGate(CircuitComponentCode code)
    {
        return
            code == CircuitComponentCode.GateAnd ||
            code == CircuitComponentCode.GateOr ||
            code == CircuitComponentCode.GateXor ||
            code == CircuitComponentCode.GateNand ||
            code == CircuitComponentCode.GateNor ||
            code == CircuitComponentCode.GateXnor;
    }

    private static ulong GetId()
    {
        var id = IdGenerator.GenerateRandom64();

        while (!_takedIds.Add(id))
            id = IdGenerator.GenerateRandom64();

        return id;
    }
}