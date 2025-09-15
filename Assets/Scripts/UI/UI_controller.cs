using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class UI_controller : MonoBehaviour
{
    public CopyedObjectUI copyedObject;

    [SerializeField] private PostProcessVolume timeStopVolume;
    private string GetOriginalName(string objectName)
    {
        // Удаляем "(Clone)" из имени, если оно присутствует
        return objectName.Replace("(Clone)", "").Trim();
    }

    public void SetCopyiedObjectImage(GameObject obj)
    {
        copyedObject.SetName(GetOriginalName(obj.name.ToString()));
        copyedObject.SetImage(obj.GetComponent<SpriteRenderer>());
    }

    public void EnableTimeStopVolume()
    {
        timeStopVolume.enabled = true;
    }

    public void DisableTimeStopVolume()
    {
        timeStopVolume.enabled = false;
    }

}
