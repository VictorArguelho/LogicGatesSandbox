using Unity.VisualScripting;
using UnityEngine;

public class ComponentPreview : Singleton<ComponentPreview>
{
    public static void StartPreview(Sprite sprite, float scale) =>
        Instance.AddComponent<Preview>().Initialize(sprite, scale, InputManager.MouseWorldPosition);
}