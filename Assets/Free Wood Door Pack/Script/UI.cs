using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    [SerializeField] TMP_Text munitionsActivesUI;
    [SerializeField] TMP_Text munitionsUI;
    shooting tir;

    void Start()
    {
        tir = GameObject.FindWithTag("Player").GetComponentInChildren<shooting>();
    }

    void Update()
    {
        // Mettre à jour le texte du UI pour afficher les munitions chargées et possédées du joueur avec concaténation
        munitionsActivesUI.text = tir.munitionsActives + " / " + tir.munitionsCapacite.ToString();
        munitionsUI.text = tir.munitions.ToString();
    }
}
