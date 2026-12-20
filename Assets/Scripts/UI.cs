using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    [Header("Affichage des munitions")]
    [SerializeField] TMP_Text munitionsActivesUI;
    [SerializeField] TMP_Text munitionsUI;

    [Header("Consignes")]
    [SerializeField] TMP_Text consignesUI;

    [Header("affichage du score")]

    [SerializeField] TMP_Text scoreUI;

    shooting tir;

    void Start()
    {
        // Récupérer le script de tir et afficher la consigne initiale.
        tir = GameObject.FindWithTag("Player").GetComponentInChildren<shooting>();
        consignesUI.text = "Survivez a vos assaillants!";
    }

    void Update()
    {
        // Mettre à jour le texte du UI pour afficher les munitions chargées et possédées du joueur avec concaténation
        munitionsActivesUI.text = tir.munitionsActives + " / " + tir.munitionsCapacite.ToString();
        munitionsUI.text = tir.munitions.ToString();
        int score = PlayerPrefs.GetInt("score", 0);
        scoreUI.text = "Score: " + score;
    }
}
