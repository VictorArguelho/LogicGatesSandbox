using UnityEngine;

[CreateAssetMenu(fileName = "Circuit", menuName = "Data", order = 1)]
public class CircuitDataAsset : ScriptableObject
{
    [SerializeField] private CircuitData _data;

    public CircuitData Data => _data;
}