using UnityEngine;

public class BlackHole : MonoBehaviour
{
    [SerializeField] private float _force = 500f;

    private Vector3 _direction = Vector3.forward;
    private Vector3 _attraction = Vector3.up;

    private void OnTriggerStay(Collider other)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, transform.localScale.x);

        foreach (Collider hit in hits)
        {
            Rigidbody rigidbody = hit.GetComponent<Rigidbody>();

            if (rigidbody != null)
            {
                rigidbody.linearVelocity = _direction + _attraction;
            }
        }
    }
}
