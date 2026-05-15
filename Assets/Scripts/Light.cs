using UnityEngine;

public class Light : MonoBehaviour
{
    [SerializeField]
    float speed = 3;
    [SerializeField]
    int num;

    Renderer rend;
    float alfa = 0;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        if(!(rend.material.color.a <= 0))
        {
            rend.material.color = new Color(rend.material.color.r, rend.material.color.g, rend.material.color.b, alfa);
        }

        if(num == 1)
        {
            if (Input.GetKeyDown(KeyCode.D))
            {
                Debug.Log("Light1 PUSH");
                ColorChange();
            }
        }
        if (num == 2)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                ColorChange();
            }
        }
        if (num == 3)
        {
            if (Input.GetKeyDown(KeyCode.J))
            {
                ColorChange();
            }
        }
        if (num == 4)
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                ColorChange();
            }
        }

        alfa -= speed*Time.deltaTime;
    }

    void ColorChange()
    {
        alfa = 0.3f;
        rend.material.color = new Color(rend.material.color.r, rend.material.color.g, rend.material.color.b, alfa);
    }
}
