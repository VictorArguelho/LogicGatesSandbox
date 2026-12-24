public class GameManager : Singleton<GameManager>
{
    protected override void Awake()
    {
        base.Awake();
        InputManager.OnSpawn += HandleSpawn;
    }

    private void HandleSpawn() =>
        CircuitSpawner.SpawnCircuit(
            CircuitMenu.CurrentSelected, 
            InputManager.MouseWorldPosition
        );
}