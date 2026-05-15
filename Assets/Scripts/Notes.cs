using UnityEngine;

public class Notes : MonoBehaviour
{
    float noteSpeed = 5.0f;

    void Update()
    {
        transform.position -= transform.forward * Time.deltaTime * noteSpeed;
    }
}
