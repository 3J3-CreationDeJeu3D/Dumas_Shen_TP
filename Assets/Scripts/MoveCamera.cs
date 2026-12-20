// https://www.youtube.com/watch?v=XAC8U9-dTZU

using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    [Header("Cible de la caméra")]
    public Transform player;

    void Update()
    {
        // Suivre la position du joueur à chaque image.
        transform.position = player.transform.position;
    }
}
