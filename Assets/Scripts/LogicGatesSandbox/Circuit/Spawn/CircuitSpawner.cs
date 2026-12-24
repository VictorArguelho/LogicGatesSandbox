using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CircuitSpawner : Singleton<CircuitSpawner>
{
    public static void Spawn(CircuitData data, Vector2 position)
    {
        switch (data.Type)
        {
            case CircuitType.Gate or CircuitType.Utility:
                CircuitComponentSpawner.Spawn(data.ComponentCode, position);
                break;

            case CircuitType.Compact:
                CircuitCompactSpawner.Spawn(data.CompactData, position);
                break;

            case CircuitType.Saved:
                CircuitSavedSpawner.Spawn(data.RestoreData, position);
                break;
        }
    }

}