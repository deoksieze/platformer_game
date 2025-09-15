using UnityEngine;

public class PasteObject : MonoBehaviour
{
    public GameObject player;
    public PlayerCopyPastAbility playerScript;
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerScript = player.GetComponent<PlayerCopyPastAbility>();
    }

    private void OnMouseDown() {
        if (playerScript.GetCopyedObject() != null)
        {
            if (Vector2.Distance(player.transform.position, gameObject.transform.position) < playerScript.GetPasteRange())
            {
                Debug.Log("Вставляем в пределах дистанции");
                Instantiate(playerScript.GetCopyedObject(), transform.position, transform.rotation);
                Destroy(this.gameObject);
            }

            else
            {
                Debug.Log("Пытаемся вставить за пределами дистанции");
            }
        }
    }
}
