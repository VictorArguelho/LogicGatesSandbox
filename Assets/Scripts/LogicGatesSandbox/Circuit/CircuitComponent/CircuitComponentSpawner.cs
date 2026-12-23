using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CircuitComponentSpawner : Singleton<CircuitComponentSpawner>
{
    private static readonly HashSet<ulong> _takedIds = new();
    [SerializeField] private SerializableDictionary<CircuitComponentCode, CircuitComponent> _prefabs;

    public static void Spawn(CircuitComponentData data, Vector2 position)
    {
        var prefab = Instance._prefabs.Dictionary[data.Code];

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