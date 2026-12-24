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
                ComponentPreview.StartPreview(data.MenuImage, data.PreviewScale);
                break;

            case CircuitType.Compact:
                CompactPreview.StartPreview(data.ElementData.CompactData);
                break;

            case CircuitType.Restore:
                RestorePreview.StartPreview(data.RestoreData);
                break;
        }
    }
}