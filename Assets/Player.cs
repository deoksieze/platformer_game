using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Rendering;

//UI PART
using UnityEngine.UI;


public class Player : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public GameObject CopyedObject;

    public GameObject CanBeCopied;

    public bool CopiedInAura = false;

    public Text isCopied_object;
    public RawImage isCopiedImage;

    public bool timeStoped = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //MOVEMENT
        if(Input.GetKeyDown(KeyCode.D))
        {
            myRigidBody.linearVelocity += Vector2.right * 5;
        }

        if(Input.GetKeyDown(KeyCode.A))
        {
            myRigidBody.linearVelocity += Vector2.left * 5;
        }

        if(Input.GetKeyDown(KeyCode.W))
        {
            myRigidBody.linearVelocity += Vector2.up * 5;
        }


        //COPY & PASTE STUF
        if(Input.GetKeyDown(KeyCode.V))
        {
            Instantiate(CopyedObject, transform.position + Vector3.left * 3, transform.rotation);
        }

        if(Input.GetKeyDown(KeyCode.C) && timeStoped)
        {
            CopyedObject = CanBeCopied;
        }


        //SLOW and SPEED TIME STUF
        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            Time.timeScale = 0f;
            timeStoped = true;
        }

        if(Input.GetKeyDown(KeyCode.Q))
        {
            Time.timeScale = 1f;
            timeStoped = false;
        }

        if (CopyedObject != null)
        {
            isCopied_object.text = GetOriginalName(CopyedObject.name.ToString());
            isCopiedImage.texture = CopyedObject.GetComponent<SpriteRenderer>().sprite.texture;
            isCopiedImage.color = CopyedObject.GetComponent<SpriteRenderer>().color;

        }
        else{
            isCopied_object.text = "No copied objects";
        }
    }

    public void UpdateVariable(GameObject newValue)
    {
        CanBeCopied = newValue;
        Debug.Log("someVariable изменена на: " + CanBeCopied);
    }

    public void CopyObjec(GameObject newValue){
        CopyedObject = newValue;
        Debug.Log("Был скопирован объект: " + newValue.name);
    }

    private string GetOriginalName(string objectName)
    {
        // Удаляем "(Clone)" из имени, если оно присутствует
        return objectName.Replace("(Clone)", "").Trim();
    }
}
