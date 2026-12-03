
using UnityEngine;

public class rotationcontroller : MonoBehaviour
{
    public Vector3 rotationVector;

    void Update()
    {
        transform.Rotate(rotationVector * Time.deltaTime);
    }
}

