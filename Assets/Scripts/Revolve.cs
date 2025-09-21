using UnityEngine;

public class Revolve : MonoBehaviour
{
    [SerializeField] public float revolveSpeed = 20f;
    Vector2 pivotPoint = Vector2.zero;
    Vector3 axis = Vector3.forward;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            revolveSpeed *= -1;
        }
        transform.RotateAround(pivotPoint, axis, revolveSpeed * Time.deltaTime);
    }
}
