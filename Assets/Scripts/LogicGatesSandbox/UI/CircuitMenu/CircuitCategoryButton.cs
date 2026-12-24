using UnityEngine;

public class CircuitCategoryButton : MonoBehaviour
{
    [SerializeField] private CircuitType _category;

    public void Select() =>
        CircuitMenu.CurrentCategory = _category;
}