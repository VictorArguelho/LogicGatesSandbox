using Unity.VisualScripting;
using UnityEngine;

public class SpawnPreview : Singleton<SpawnPreview>
{
    protected override void Awake()
    {
        base.Awake();
        InputManager.OnStartSpawnPreview += HandleStartSpawnPreview;
        InputManager.OnStartPastePreview += HandleStartPastePreview;
    }

    private static void HandleStartSpawnPreview()
    {
        var data = CircuitMenu.CurrentSelected;

        if (
            data.Type == CircuitType.Gate || 
            data.Type == CircuitType.Utility || 
            data.Type == CircuitType.Compact
            )
            StartElementPreview(data.ElementData, InputManager.MouseWorldPosition, true);
        else
            StartRestorePreview(data.RestoreData, true);
    }

    private static void HandleStartPastePreview() =>
        StartRestorePreview(Clipboard.GetRestoreData(), false);

    private static void StartElementPreview(ElementData data, Vector2 position, bool isIspawn) =>
        Instance.AddComponent<Preview>().Initialize(data, position, isIspawn);

    public static void StartRestorePreview(CircuitRestoreData data, bool isSpawn)
    {
        foreach (var element in data.Elements)
            StartElementPreview(
                element.ElementData,
                InputManager.MouseWorldPosition + element.RelativePosition,
                isSpawn
            );
    }
}