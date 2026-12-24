using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CircuitSpawner : Singleton<CircuitSpawner>
{
    public static void SpawnCircuit(CircuitData data, Vector2 position)
    {
        switch (data.Type)
        {
            case CircuitType.Gate or CircuitType.Utility or CircuitType.Compact:
                SpawnElement(data.ElementData, position);
                break;

            case CircuitType.Restore:
                SpawnRestore(data.RestoreData, position);
                break;
        }
    }

    public static IElement SpawnElement(ElementData data, Vector2 position)
    {
        switch (data.Type)
        {
            case CircuitType.Gate or CircuitType.Utility:
                return ComponentSpawner.Spawn(data, position);

            case CircuitType.Compact:
                return CompactSpawner.Spawn(data, position);
        }

        return null;
    }

    public static void SpawnRestore(CircuitRestoreData data, Vector2 position) =>
        RestoreSpawner.Spawn(data, position);
}