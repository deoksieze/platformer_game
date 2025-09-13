using UnityEngine;
using UnityEngine.InputSystem;

public class Copy_object : MonoBehaviour
{
    public GameObject player;
    public PlayerCopyPastAbility playerscript;
    // public GameObject parent = Component.gameObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerscript = player.GetComponent<PlayerCopyPastAbility>();
    }

    // Update is called once per frame
    void Update()   
    {
        
    }

    private void OnMouseDown() {
        if (Vector2.Distance(player.transform.position, gameObject.transform.position) < 3) 
        {
            Debug.Log("Объект был кликнут в пределах дистанции");
            playerscript.CopyObject(gameObject);
        }

        else{
            Debug.Log("Объект был кликнут, но не может быть скопирован"); 
        }  
    }
}
