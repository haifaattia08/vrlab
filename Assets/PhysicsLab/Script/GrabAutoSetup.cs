using UnityEngine;

/// <summary>
/// Ajoute GrabSetup automatiquement aux objets dont le nom contient
/// un des mots de la liste. A placer sur un objet vide "GrabManager".
/// </summary>
[DefaultExecutionOrder(-200)]
public class GrabAutoSetup : MonoBehaviour
{
    [Tooltip("Un objet est rendu saisissable si son nom contient un de ces textes")]
    public string[] nameContains = { "florence_flask", "Beaker (", "forceps" };

    [Tooltip("Ignore les objets dont le nom contient un de ces textes")]
    public string[] nameExcludes = { "liquid", "Boiling", "rack", "Light" };

    void Awake()
    {
        Transform[] all = FindObjectsByType<Transform>(FindObjectsSortMode.None);
        int count = 0;

        foreach (Transform t in all)
        {
            if (!Matches(t.name)) continue;
            if (t.GetComponent<GrabSetup>() != null) continue;
            if (t.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor>() != null) continue;

            t.gameObject.AddComponent<GrabSetup>();
            count++;
        }

        Debug.Log($"[GrabAutoSetup] {count} objet(s) rendu(s) saisissable(s).");
    }

    bool Matches(string n)
    {
        bool included = false;
        foreach (string s in nameContains)
            if (!string.IsNullOrEmpty(s) && n.Contains(s)) { included = true; break; }
        if (!included) return false;

        foreach (string s in nameExcludes)
            if (!string.IsNullOrEmpty(s) && n.Contains(s)) return false;
        return true;
    }
}
