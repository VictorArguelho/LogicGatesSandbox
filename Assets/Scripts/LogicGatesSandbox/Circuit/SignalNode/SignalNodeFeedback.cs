using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(SignalNode))]
public class SignalNodeFeedback : MonoBehaviour
{
    [SerializeField] private Sprite _offSprite;
    [SerializeField] private Sprite _onSprite;

    private SpriteRenderer _renderer;
    private SignalNode _node;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _node = GetComponent<SignalNode>();
    }

    private void OnEnable() =>
        _node.OnSignalChange += HandleChangeSignal;

    private void OnDisable() =>
        _node.OnSignalChange -= HandleChangeSignal;

    private void HandleChangeSignal(bool value) =>
        _renderer.sprite = value ? _onSprite : _offSprite;
}