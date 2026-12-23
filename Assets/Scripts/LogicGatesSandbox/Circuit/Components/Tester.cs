using UnityEngine;

public class Tester : MonoBehaviour
{
    private void Awake()
    {
        CircuitComponentSpawner.Spawn(new CircuitComponentData(CircuitComponentCode.GateAnd), Vector2.zero);
        CircuitComponentSpawner.Spawn(new CircuitComponentData(CircuitComponentCode.ToggablePort), Vector2.zero);
    }
}