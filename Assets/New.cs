using System;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class New : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Transform parentTransform;
    Rigidbody2D parentRigidBody2D;
    public Player player_script;

    void Start()
    {
        parentTransform = transform.parent;
        parentRigidBody2D = parentTransform.GetComponent<Rigidbody2D>();
        player_script = parentTransform.GetComponent<Player>();


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.gameObject.tag == "Copy_object")
        {
            Console.WriteLine(transform.parent.name);
            player_script.UpdateVariable(collision.gameObject);
        }  
    }
}
