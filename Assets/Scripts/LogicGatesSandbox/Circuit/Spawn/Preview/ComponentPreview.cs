using Unity.VisualScripting;
using UnityEngine;

public class ComponentPreview : Singleton<ComponentPreview>
{
    public static void StartPreview(Sprite sprite) =>
        Instance.AddComponent<Preview>().Initialize(sprite, InputManager.MouseWorldPosition);
}