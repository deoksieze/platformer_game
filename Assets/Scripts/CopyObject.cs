using UnityEngine;
using UnityEngine.InputSystem;

public class CopyObject : MonoBehaviour
{

    [SerializeField]
    private ItemType itemType;

    public ItemType GetItemType() => itemType;

    private void OnMouseDown()
    {
        PlayerCopyPastAbility.OnCopyClicked?.Invoke(this);
    }
}
