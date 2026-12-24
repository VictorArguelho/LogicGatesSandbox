public class GameManager : Singleton<GameManager>
{
    protected override void Awake()
    {
        base.Awake();
        InputManager.OnSpawn += HandleSpawn;
    }

    private void HandleSpawn() =>
        CircuitSpawner.Spawn(
            CircuitMenu.CurrentSelected, 
            InputManager.MouseWorldPosition
        );
}