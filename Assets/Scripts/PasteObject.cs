using UnityEngine;

public class PasteObject : MonoBehaviour
{
    [SerializeField]
    private ItemType itemType;
    public ItemType GetAllowedType() => itemType;

    private void OnMouseDown()
    {
        PlayerCopyPastAbility.OnPasteClicked?.Invoke(this);
    }
}
