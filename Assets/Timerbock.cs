using UnityEngine;

public class Timerbock : MonoBehaviour
{
    public bool IsSolid = true;
    public float timer = 0;
    public float switchTime =5f;
    private BoxCollider box;
    private Renderer render;
    public Material solidMat;
    public Material nonsolidMat;

    private void Start()
    {
        box = GetComponent<BoxCollider>();

        render = GetComponent<Renderer>();

        if(IsSolid == false)
        {
            box.enabled = false;
            render.material = nonsolidMat;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= switchTime)
        {
            if (IsSolid == true)
            {
                IsSolid = false;
                box.enabled = false;
                render.material = nonsolidMat;
            }
            else
            {
                IsSolid = true;
                box.enabled = true;
                render.material = solidMat;
            }
            timer = 0;
        }
    }
}