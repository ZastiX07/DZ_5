using UnityEngine;

public class Conveyor : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    [SerializeField] private Vector3 _direction = Vector3.forward;

    private void OnCollisionStay(Collision collision)
    {
        Rigidbody rigidbody = collision.gameObject.GetComponent<Rigidbody>();

        if (rigidbody != null)
            rigidbody.linearVelocity = _direction * _speed;
    }
}