using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UI02 : MonoBehaviour
{
    [Header("Affichage des scores")]
    [SerializeField] TMP_Text scoreUI;
    [SerializeField] TMP_Text meilleurScoreUI;
    [SerializeField] TMP_Text totalScoreUI;

    void Start()
    {
        // Récupérer les scores sauvegardés
        int score = PlayerPrefs.GetInt("score", 0);
        int meilleurScore = PlayerPrefs.GetInt("MeilleurScore", 0);
        int totalScore = PlayerPrefs.GetInt("totalScore", 0);

        // Libère le curseur verrouillé par le joueur dans la scène précédente
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Affichage Score
        meilleurScoreUI.text = "Meilleur Score: " + meilleurScore.ToString();
        totalScoreUI.text = "Nombre Total de TUNGS vaincus: " + totalScore.ToString();
        // Ne display le score actuel que si on est en fin de partie
        if (SceneManager.GetActiveScene().name == "Intro") { return; }
        scoreUI.text = "Score Derniere Partie: " + score.ToString();
    }

    public void Rejouer()
    {
        SceneManager.LoadScene("Intro");
    }

    public void Quitter()
    {
        Application.Quit();
    }

    public void Jouer()
    {
        PlayerPrefs.SetInt("score", 0);
        SceneManager.LoadScene("Discussion");
    }
}