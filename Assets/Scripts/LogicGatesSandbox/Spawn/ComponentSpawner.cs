using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class ModuleSpawner : Singleton<ModuleSpawner>
{
    [SerializeField] private Module _doubleInputGatePrefab;
    [SerializeField] private SerializableDictionary<ModuleCode, Module> _circuitComponentPrefabs;
    private static readonly HashSet<ulong> _takedIds = new();

    public static IElement Spawn(ElementData data, Vector2 position)
    {
        var prefab = Instance.GetPrefab(data.ComponentCode);

        var circuitComponent = Instantiate(prefab, position, Quaternion.identity);
        circuitComponent.Initialize(data, GetId());
        return circuitComponent;
    }

    private Module GetPrefab(ModuleCode code)
    {
        if (IsDoubleInputGate(code))
            return _doubleInputGatePrefab;

        return _circuitComponentPrefabs.Dictionary[code];
    }

    private static bool IsDoubleInputGate(ModuleCode code)
    {
        return
            code == ModuleCode.GateAnd ||
            code == ModuleCode.GateOr ||
            code == ModuleCode.GateXor ||
            code == ModuleCode.GateNand ||
            code == ModuleCode.GateNor ||
            code == ModuleCode.GateXnor;
    }

    private static ulong GetId()
    {
        var id = IdGenerator.GenerateRandom64();

        while (!_takedIds.Add(id))
            id = IdGenerator.GenerateRandom64();

        return id;
    }
}