
using UnityEngine;
using TMPro;
using System.Globalization;

// SERVEUR (interface d'administration) : à mettre sur l'objet Manager.
// Les options du Dropdown doivent être les scènes de jeu DANS L'ORDRE des niveaux :
// option 1 = niveau 1 (Jeu), option 2 = niveau 2 (Jeu 1), etc.
public class PlayerUIManager : MonoBehaviour
{
    [Header("Scene")]
    public TMP_Dropdown sceneDropdown;

    [Header("Position")]
    public TMP_InputField positionX;
    public TMP_InputField positionY;

    [Header("Rotation")]
    public TMP_InputField rotationX;
    public TMP_InputField rotationY;

    [Header("Scale")]
    public TMP_InputField scaleX;
    public TMP_InputField scaleY;

    [Header("Messages et progression (facultatif)")]
    public TMP_Text texteStatut;

    [Header("Contrôle anti-triche automatique, en secondes (0 = désactivé)")]
    public float intervalleControle = 2f;

    private PlayerDatabase database;
    private float prochainControle;

    private void Start()
    {
        database = new PlayerDatabase();

        LoadData();
    }

    // Le serveur surveille le fichier JSON en continu
    private void Update()
    {
        if (intervalleControle <= 0f || database == null) return;
        if (Time.time < prochainControle) return;
        prochainControle = Time.time + intervalleControle;

        PlayerData data = database.GetPlayer(true);
        if (data == null) return;

        if (VerifierProgression(data))
        {
            database.SavePlayer(data);
            AfficherDonnees(data);
        }
    }

    // ---------- Bouton "Load" : charger les données du fichier JSON ----------
    public void LoadData()
    {
        PlayerData data = database.GetPlayer();

        if (data == null)
        {
            Debug.LogWarning("No player record found.");
            Statut("Aucun joueur enregistré : lance le jeu une première fois.", new Color(0.8f, 0.45f, 0f));
            return;
        }

        bool corrige = VerifierProgression(data);
        if (corrige) database.SavePlayer(data);

        AfficherDonnees(data);

        if (!corrige) Statut(InfoJoueur(data), Color.black);

        Debug.Log("Player data loaded successfully.");
    }

    private void AfficherDonnees(PlayerData data)
    {
        // Load saved scene into dropdown.
        int sceneIndex = sceneDropdown.options.FindIndex(
            option => option.text == data.currentScene
        );

        if (sceneIndex >= 0)
            sceneDropdown.value = sceneIndex;
        else
            Debug.LogWarning("Saved scene is not in dropdown.");

        sceneDropdown.RefreshShownValue();

        // Load transform.
        if (data.transform == null)
            return;

        positionX.text = Format(data.transform.positionX);
        positionY.text = Format(data.transform.positionY);

        rotationX.text = Format(data.transform.rotationX);
        rotationY.text = Format(data.transform.rotationY);

        scaleX.text = Format(data.transform.scaleX);
        scaleY.text = Format(data.transform.scaleY);
    }

    // ---------- Bouton "Apply Transform" : modifier et enregistrer ----------
    public void ApplyTransform()
    {
        // Read existing record to preserve other information.
        PlayerData data = database.GetPlayer();

        if (data == null)
        {
            Debug.LogError("No player record exists. Cannot update.");
            Statut("Aucun joueur enregistré : impossible de modifier.", Color.red);
            return;
        }

        // Get selected scene.
        data.currentScene =
            sceneDropdown.options[sceneDropdown.value].text;

        // Validate and read input values.
        PlayerTransformData transformData =
            new PlayerTransformData();

        if (!ReadFloat(positionX, out transformData.positionX) ||
            !ReadFloat(positionY, out transformData.positionY) ||
            !ReadFloat(rotationX, out transformData.rotationX) ||
            !ReadFloat(rotationY, out transformData.rotationY) ||
            !ReadFloat(scaleX, out transformData.scaleX) ||
            !ReadFloat(scaleY, out transformData.scaleY))
        {
            Debug.LogError("Invalid transform values.");
            Statut("Valeurs invalides (utilise le point : 2.5 et pas 2,5).", Color.red);
            return;
        }

        data.transform = transformData;
        data.positionAuDepart = false;

        // Le serveur refuse une scène que le joueur n'a pas encore débloquée
        bool corrige = VerifierProgression(data);

        // Update existing player record.
        if (database.SavePlayer(data))
        {
            Debug.Log(
                "Player transform successfully updated in database."
            );

            if (corrige) AfficherDonnees(data);
            else Statut("Enregistré. " + InfoJoueur(data), new Color(0f, 0.55f, 0f));
        }
    }

    // ---------- Contrôle de la progression (anti-triche) ----------
    // Règle : le joueur peut être au plus au niveau (dernier niveau terminé + 1).
    // Retourne true si les données ont été corrigées.
    private bool VerifierProgression(PlayerData data)
    {
        int nbNiveaux = sceneDropdown.options.Count;
        if (nbNiveaux == 0) return false;

        bool corrige = false;

        // Nombre de niveaux terminés impossible
        if (data.lastCompletedLevel < 0 || data.lastCompletedLevel > nbNiveaux)
        {
            data.lastCompletedLevel = Mathf.Clamp(data.lastCompletedLevel, 0, nbNiveaux);
            corrige = true;
        }

        int niveau = NumeroNiveau(data.currentScene);
        int niveauMax = Mathf.Min(data.lastCompletedLevel + 1, nbNiveaux);

        if (niveau == 0 || niveau > niveauMax)
        {
            string ancienneScene = data.currentScene;

            // Retour au niveau autorisé, au point de départ de la scène
            data.currentScene = sceneDropdown.options[niveauMax - 1].text;
            data.positionAuDepart = true;

            string message =
                "TRICHE DÉTECTÉE : « " + ancienneScene + " » (niveau " + niveau +
                ") n'est pas autorisé, niveaux terminés : " + data.lastCompletedLevel +
                ".\nJoueur ramené au niveau " + niveauMax + " (" + data.currentScene + ").";

            Debug.LogWarning(message);
            Statut(message, Color.red);
            corrige = true;
        }

        return corrige;
    }

    // Numéro du niveau = position de la scène dans le Dropdown (0 = inconnue)
    private int NumeroNiveau(string scene)
    {
        return sceneDropdown.options.FindIndex(option => option.text == scene) + 1;
    }

    private string InfoJoueur(PlayerData data)
    {
        return "Joueur " + data.playerId + " : niveau " + NumeroNiveau(data.currentScene) +
               " (" + data.currentScene + "), niveaux terminés : " + data.lastCompletedLevel +
               (data.isGameCompleted ? ", jeu terminé" : "");
    }

    private void Statut(string message, Color couleur)
    {
        if (texteStatut == null) return;
        texteStatut.text = message;
        texteStatut.color = couleur;
    }

    private bool ReadFloat(
        TMP_InputField input,
        out float value)
    {
        return float.TryParse(
            input.text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value
        );
    }

    private string Format(float value)
    {
        return value.ToString(
            "G",
            CultureInfo.InvariantCulture
        );
    }
}
