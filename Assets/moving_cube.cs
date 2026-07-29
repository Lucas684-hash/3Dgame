using UnityEngine;
using System.Collections.Generic;

public class moving_cube : MonoBehaviour
{

    public Vector3 movementDirection = Vector3.forward;
    public float distance = 5f;
    public float speed = 2f;

    private Vector3 startPosition;
    private Vector3 endPosition;

    public List<CharacterController> riders = new List<CharacterController>();

    void Start()
    {
        startPosition = transform.position;
        endPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(Time.time * speed, distance);

        transform.position = startPosition + movementDirection.normalized * movement;

        Vector3 delta = transform.position - endPosition;

        foreach (CharacterController rider in riders)
        {
            if(riders != null)
            {
                rider.Move(delta);
            }
        }

        endPosition = transform.position; 
    }

    void OnTriggerEnter(Collider other)
    {
        CharacterController controller =
            other.GetComponent<CharacterController>();

        if(controller != null && !riders.Contains(controller))
        {
            riders.Add(controller);
        }
    }

    void OnTriggerExit(Collider other)
    {

        CharacterController controller =
    other.GetComponent<CharacterController>();

        if(controller != null)
        {
            riders.Remove(controller);
        }
        
    }
}