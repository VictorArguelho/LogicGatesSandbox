using UnityEngine;

public class CableTest : MonoBehaviour
{
    [SerializeField] private Vector2 _a;
    [SerializeField] private Vector2 _b;
    [SerializeField] private CableRenderer _renderer;

    [ContextMenu("Create")]
    public void Set()
    {
        _renderer.SetPoints(_a, _b);
    }
}