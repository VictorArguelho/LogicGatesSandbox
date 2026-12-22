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
        var id = GetRandomUlong();

        while (!_takedIds.Add(id))
            id = GetRandomUlong();

        return id;
    }

    private static ulong GetRandomUlong()
    {
        byte[] bytes = new byte[8];
        RandomNumberGenerator.Fill(bytes);
        return BitConverter.ToUInt64(bytes, 0);
    }
}