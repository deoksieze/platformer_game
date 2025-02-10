using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Rendering;

//UI PART
using UnityEngine.UI;


public class Player : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public GameObject Copyed_Object;

    public GameObject CAN_be_Copied;

    public bool Copied_in_aura = false;

    public Text isCopied_object;
    public RawImage isCopiedImage;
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
            myRigidBody.linearVelocity = Vector2.right * 5;
        }

        if(Input.GetKeyDown(KeyCode.A))
        {
            myRigidBody.linearVelocity = Vector2.left * 5;
        }

        if(Input.GetKeyDown(KeyCode.W))
        {
            myRigidBody.linearVelocity = Vector2.up * 15;
        }


        //COPY & PASTE STUF
        if(Input.GetKeyDown(KeyCode.V))
        {
            Instantiate(Copyed_Object, transform.position + Vector3.left * 3, transform.rotation);
        }

        if(Input.GetKeyDown(KeyCode.C))
        {
            Copyed_Object = CAN_be_Copied;
        }


        //SLOW and SPEED TIME STUF
        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            Time.timeScale = 0f;
        }

        if(Input.GetKeyDown(KeyCode.Q))
        {
            Time.timeScale = 1f;
        }

        if (Copyed_Object != null)
        {
            isCopied_object.text = GetOriginalName(Copyed_Object.name.ToString());
            isCopiedImage.texture = Copyed_Object.GetComponent<SpriteRenderer>().sprite.texture;
            isCopiedImage.color = Copyed_Object.GetComponent<SpriteRenderer>().color;

        }
        else{
            isCopied_object.text = "No copied objects";
        }
    }

    public void UpdateVariable(GameObject newValue)
    {
        CAN_be_Copied = newValue;
        Debug.Log("someVariable изменена на: " + CAN_be_Copied);
    }

    private string GetOriginalName(string objectName)
    {
        // Удаляем "(Clone)" из имени, если оно присутствует
        return objectName.Replace("(Clone)", "").Trim();
    }
}
