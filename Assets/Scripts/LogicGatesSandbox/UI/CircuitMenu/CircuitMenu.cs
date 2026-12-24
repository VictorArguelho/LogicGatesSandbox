using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CircuitMenu : Singleton<CircuitMenu>
{
    [SerializeField] private Transform _circuitButtonsContent;
    [SerializeField] private CircuitButton _circuitButtonPrefab;
    [SerializeField] private CircuitDataAsset[] _circuitComponentsData;

    private static List<CircuitDataAsset> _circuitsData;
    private static CircuitType _currentCategory = CircuitType.Gate;

    public static event Action<CircuitData> OnCircuitSelect;
    public static event Action<CircuitData> OnShowCircuitInfo;

    public static CircuitType CurrentCategory
    {
        get => _currentCategory;
        set
        {
            if (value == _currentCategory)
                return;

            _currentCategory = value;
            Refresh();
        }
    }

    public static CircuitData CurrentSelected { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        _circuitsData = new(_circuitComponentsData);
    }

    private void Start() =>
        Refresh();

    public static void AddCircuitData(CircuitDataAsset data)
    {
        if (_circuitsData.Contains(data))
            return;

        _circuitsData.Add(data);

        if (data.Data.Type == CurrentCategory)
            Instance.CreateCircuitButton(data);
    }

    public static void HandleCircuitSelected(CircuitData data)
    {
        CurrentSelected = data;
        OnCircuitSelect?.Invoke(data);
    }

    public static void HandleShowCircuitInfo(CircuitData data) =>
        OnShowCircuitInfo?.Invoke(data);

    private static void Refresh()
    {
        Instance.ClearItems();
        Instance.CreateCircuitButtons();
    }

    private void ClearItems()
    {
        foreach (Transform child in _circuitButtonsContent)
            Destroy(child.gameObject);
    }

    private void CreateCircuitButtons()
    {
        foreach (var circuit in _circuitsData)
            CreateCircuitButton(circuit);
    }

    private void CreateCircuitButton(CircuitDataAsset data)
    {
        if (data.Data.Type != CurrentCategory)
            return;

        var circuitButton = Instantiate(
            _circuitButtonPrefab,
            _circuitButtonsContent
        );

        circuitButton.Initialize(data);
    }
}