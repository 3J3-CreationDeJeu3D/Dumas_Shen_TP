using System.Collections;
using UnityEngine;

public class generateurMechants : MonoBehaviour
{
    [SerializeField] GameObject prefabMechant;
    [SerializeField] Transform pointSpawn;
    [SerializeField] float cooldown = 5f;

    void Start()
    {
        StartCoroutine(RoutineSpawn());
    }

    IEnumerator RoutineSpawn()
    {
        while (true)
        {
            Instantiate(prefabMechant, pointSpawn.position, pointSpawn.rotation);
            yield return new WaitForSeconds(cooldown);
        }
    }
}
