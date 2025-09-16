using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;


public class PlayerCopyPastAbility : MonoBehaviour
{
    public static Action<CopyObject> OnCopyClicked;
    public static Action<PasteObject> OnPasteClicked;

    [SerializeField] private PostProcessVolume timeStopVolume;

    public struct CopiedObject
    {
        public GameObject prefab;
        public ItemType itemType;
    }

    CopiedObject copiedObject;
    [SerializeField] private float copyRange;
    [SerializeField] private float pasteRange;

    public UI_controller uI;
    private bool timeStopped = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            ToggleTime();
        }
    }

    private void ToggleTime()
    {
        if (timeStopped)
        {
            Time.timeScale = 1f;
            timeStopped = false;
            uI.DisableTimeStopVolume();
        }
        else
        {
            Time.timeScale = 0f;
            timeStopped = true;
            uI.EnableTimeStopVolume();
        }
    }

    public void TryCopy(CopyObject target)
    {
        if (!timeStopped) return;

        if (Vector2.Distance(transform.position, target.transform.position) <= copyRange)
        {
            copiedObject.prefab = target.gameObject;
            copiedObject.itemType = target.GetItemType();
            uI.SetCopyiedObjectImage(target.gameObject);
            Debug.Log($"Скопирован объект {target.name}");
        }
    }


    public void TryPaste(PasteObject target)
    {
        if (!timeStopped) return;

        if (copiedObject.prefab == null) return;

        if (copiedObject.itemType == target.GetAllowedType() &&
            Vector2.Distance(transform.position, target.transform.position) <= pasteRange)
        {
            Instantiate(copiedObject.prefab, target.transform.position, target.transform.rotation);
            Destroy(target.gameObject);
            Debug.Log("Объект вставлен!");
        }
        else
        {
            Debug.Log("Не могу вставить объект сюда");
        }

    }

    public CopiedObject GetCopyedObject() { return copiedObject; }
    public float GetCopyRange() { return copyRange; }
    public float GetPasteRange() { return pasteRange; }

    public bool isTimeStopped() { return timeStopped; }


    private void OnEnable()
    {
        OnCopyClicked += TryCopy;
        OnPasteClicked += TryPaste;
    }

    private void OnDisable()
    {
        OnCopyClicked -= TryCopy;
        OnPasteClicked -= TryPaste;
    }

}
