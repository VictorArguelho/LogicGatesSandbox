public class SpawnPreview : Singleton<SpawnPreview>
{
    protected override void Awake()
    {
        base.Awake();
        InputManager.OnStartSpawnPreview += HandleStartPreview;
    }

    private static void HandleStartPreview()
    {
        var data = CircuitMenu.CurrentSelected;

        switch (data.Type)
        {
            case CircuitType.Gate or CircuitType.Utility:
                ComponentPreview.StartPreview(data.MenuImage);
                break;

            case CircuitType.Compact:
                CompactPreview.StartPreview(data.CompactData);
                break;

            case CircuitType.Saved:
                SavedPreview.StartPreview(data.RestoreData);
                break;
        }
    }
}