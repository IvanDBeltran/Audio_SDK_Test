using UnityEngine;

public class ForwardMover : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float distance = 10f;
    private void FixedUpdate()
    {
        if (transform.position.z >= distance)
        {
            speed *= -1;
        }
        else if (transform.position.z <= -distance)
        {
            speed *= -1;
        }
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
    
}
