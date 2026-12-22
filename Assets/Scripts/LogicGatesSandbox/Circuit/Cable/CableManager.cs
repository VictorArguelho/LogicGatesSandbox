using UnityEngine;

public class CableManager : Singleton<CableManager>
{
    [SerializeField] CircuitCable _prefab;
    [SerializeField] private Cable _previewPrefab;

    private Cable _previewCable;
    private SignalNode _outConnection;

    protected override void Awake()
    {
        base.Awake();

        _previewCable = Instantiate(_previewPrefab);
        _previewCable.gameObject.SetActive(false);

        SignalNodeManager.OnStartConnection += HandleStartConnection;
        SignalNodeManager.OnEndConnection += HandleEndConnection;
        SignalNodeManager.OnConnect += CreateCable;
    }

    private void HandleStartConnection(SignalNode node)
    {
        _outConnection = node;
        _outConnection.OnMove += HandleRefreshPreview;
        _previewCable.gameObject.SetActive(true);
        InputManager.OnMouseMove += HandleRefreshPreview;
    }

    private void HandleEndConnection()
    {
        if (_outConnection != null)
        {
            _outConnection.OnMove -= HandleRefreshPreview;
            _outConnection = null;
        }

        _previewCable.gameObject.SetActive(false);
        InputManager.OnMouseMove -= HandleRefreshPreview;
    }

    private void CreateCable(SignalNode outNode, SignalNode inNode)
    {
        var cable = Instantiate(_prefab);
        cable.Initialize(outNode, inNode);
    }

    private void HandleRefreshPreview()
    {
        if (_outConnection == null)
            return;

        _previewCable.SetPoints(
            _outConnection.GetPosition(), 
            InputManager.MouseWorldPosition
        );
    }
}