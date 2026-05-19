using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private float _cooldown = 1f;
    [SerializeField] private float _count = 1f;


    private void Awake()
    {
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_prefab != null)
                    Instantiate(_prefab, transform.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(_cooldown);
        }
    }
}
