using UnityEngine;
using UnityEngine.InputSystem;

public class CopyObject : MonoBehaviour
{
    private GameObject player;
    private PlayerCopyPastAbility playerScript;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<PlayerCopyPastAbility>();
    }
    private void OnMouseDown() {
        if (Vector2.Distance(player.transform.position, gameObject.transform.position) < playerScript.GetCopyRange()) 
        {
            playerScript.CopyObject(gameObject);
        }

        else{
            Debug.Log("Объект был кликнут, но не может быть скопирован"); 
        }  
    }
}
