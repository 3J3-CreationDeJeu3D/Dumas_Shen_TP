using System.Collections;
using UnityEngine;

public class generateurItems1 : MonoBehaviour
{
    [Header("Objet à générer")]
    [SerializeField] GameObject prefabItem;

    [Header("Cooldown")]
    [SerializeField] float delaiMinimal = 10f;
    [SerializeField] float delaiMaximal = 120f;

    float cooldown;

    void Start()
    {
        // Choisir le délai avant la prochaine apparition.
        cooldown = Random.Range(delaiMinimal, delaiMaximal);
        StartCoroutine(RoutineSpawn());
    }

    IEnumerator RoutineSpawn()
    {
        // Le point de spawn est le cube enfant de ce spawner
        Transform pointSpawn = transform.GetChild(0);

        // Faire apparaître les objets au-dessus du point prévu.
        while (true)
        {
            Instantiate(prefabItem, pointSpawn.position + Vector3.up * 1.1f, pointSpawn.rotation);
            yield return new WaitForSeconds(cooldown);
            // Choisir le délai avant la prochaine apparition.
            cooldown = Random.Range(delaiMinimal, delaiMaximal);
        }
    }
}
