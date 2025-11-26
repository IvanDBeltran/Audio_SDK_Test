using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private Vector3 axis = Vector3.up;
    private void FixedUpdate()
    {
        transform.Rotate(axis, speed * Time.deltaTime);
    }
  
}
