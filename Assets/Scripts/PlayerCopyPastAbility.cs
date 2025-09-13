using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;


//UI PART
using UnityEngine.UI;


public class PlayerCopyPastAbility : MonoBehaviour
{
    public GameObject CopyedObject;

    public GameObject CanBeCopied;

    public bool CopiedInAura = false;

    public Text isCopied_object;
    public RawImage isCopiedImage;

    public bool timeStoped = false;
    [SerializeField] private PostProcessVolume timeStopVolume;

    void Start()
    {
        isCopied_object.text = "No copied objects";
    }
    void Update()
    {

        //COPY & PASTE STUF
        if (Input.GetKeyDown(KeyCode.V))
        {
            Instantiate(CopyedObject, transform.position + Vector3.left * 3, transform.rotation);
        }


        //STOP and SPEED TIME STUF
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            ToggleTime();
        }
    }

    public void CopyObject(GameObject newValue)
    {
        CopyedObject = newValue;
        isCopied_object.text = GetOriginalName(CopyedObject.name.ToString());
        isCopiedImage.texture = CopyedObject.GetComponent<SpriteRenderer>().sprite.texture;
        isCopiedImage.color = CopyedObject.GetComponent<SpriteRenderer>().color;
    }

    private string GetOriginalName(string objectName)
    {
        // Удаляем "(Clone)" из имени, если оно присутствует
        return objectName.Replace("(Clone)", "").Trim();
    }

    private void ToggleTime()
    {
        if (timeStoped)
        {
            Time.timeScale = 1f;
            timeStoped = false;
            timeStopVolume.enabled = false;
        }
        else
        {
            Time.timeScale = 0f;
            timeStoped = true;
            timeStopVolume.enabled = true;
        }
    }
}
