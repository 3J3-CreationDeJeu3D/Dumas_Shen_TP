using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class generateurMechants : MonoBehaviour
{
    [Header("Ennemi et point d'apparition")]
    [SerializeField] GameObject prefabMechant;
    [SerializeField] Transform pointSpawn;

    [Header("Cooldown")]
    [SerializeField] float delaiMinimal = 15f;
    [SerializeField] float delaiMaximal = 60f;

    float cooldown;

    void Start()
    {
        // Choisir un délai entre 10 et 30 secondes.
        cooldown = Random.Range(delaiMinimal, delaiMaximal);
        StartCoroutine(RoutineSpawn());
    }

    IEnumerator RoutineSpawn()
    {
        // Créer un ennemi puis attendre avant le suivant.
        while (true)
        {
            Instantiate(prefabMechant, pointSpawn.position, pointSpawn.rotation);

            yield return new WaitForSeconds(cooldown);
            // Choisir un délai entre 10 et 30 secondes.
            cooldown = Random.Range(delaiMinimal, delaiMaximal);
        }
    }
}
