using UnityEngine;
using UnityEngine.Rendering.PostProcessing;


public class PlayerCopyPastAbility : MonoBehaviour
{
    [SerializeField] private PostProcessVolume timeStopVolume;
    [SerializeField] private float copyRange;
    [SerializeField] private float pasteRange;
    private GameObject copyedObject;
    public UI_controller uI;
    public bool timeStoped = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            ToggleTime();
        }
    }

    public void CopyObject(GameObject copyedObj)
    {
        copyedObject = copyedObj;
        uI.SetCopyiedObjectImage(copyedObj);
    }

    private void ToggleTime()
    {
        if (timeStoped)
        {
            Time.timeScale = 1f;
            timeStoped = false;
            uI.DisableTimeStopVolume();
        }
        else
        {
            Time.timeScale = 0f;
            timeStoped = true;
            uI.EnableTimeStopVolume();
        }
    }

    public GameObject GetCopyedObject() { return copyedObject; }
    public float GetCopyRange() { return copyRange; }
    public float GetPasteRange() { return pasteRange; }

}
