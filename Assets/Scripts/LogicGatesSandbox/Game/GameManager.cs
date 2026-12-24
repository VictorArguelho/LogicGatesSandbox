using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] CircuitDataAsset _defaultCircuit;

    protected override void Awake()
    {
        base.Awake();
        InputManager.OnSpawn += HandleSpawn;
    }

    private void Start() =>
        CircuitMenu.HandleCircuitSelected(_defaultCircuit.Data);

    private void HandleSpawn() =>
        CircuitSpawner.SpawnCircuit(
            CircuitMenu.CurrentSelected, 
            InputManager.MouseWorldPosition
        );
}