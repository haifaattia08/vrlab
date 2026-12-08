using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Rend un objet saisissable en VR (XRI 3.x).
/// Ajoute au besoin : Collider, Rigidbody, XRGrabInteractable.
/// A glisser sur la fiole, le becher, les pinces, etc.
/// </summary>
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public class GrabSetup : MonoBehaviour
{
    [Header("Physique")]
    [Tooltip("L'objet reste fige sur la table tant qu'il n'est pas saisi")]
    public bool freezeUntilGrabbed = true;
    [Tooltip("L'objet est de nouveau fige quand on le lache")]
    public bool freezeAgainOnRelease = false;
    public float mass = 0.2f;

    [Header("Grab")]
    [Tooltip("Instantaneous = plus fiable pour la demo. Velocity = plus realiste")]
    public bool useInstantaneous = true;
    public bool throwOnDetach = true;

    [Header("Retour visuel / debug")]
    public bool highlightOnHover = true;
    public Color hoverColor = new Color(1f, 0.9f, 0.2f, 1f);
    public bool logEvents = true;

    Rigidbody rb;
    XRGrabInteractable grab;
    Renderer[] renderers;
    MaterialPropertyBlock block;

    void Awake()
    {
        EnsureCollider();
        EnsureRigidbody();
        EnsureGrabInteractable();

        renderers = GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();

        grab.hoverEntered.AddListener(OnHoverEntered);
        grab.hoverExited.AddListener(OnHoverExited);
        grab.selectEntered.AddListener(OnSelectEntered);
        grab.selectExited.AddListener(OnSelectExited);
    }

    void OnDestroy()
    {
        if (grab == null) return;
        grab.hoverEntered.RemoveListener(OnHoverEntered);
        grab.hoverExited.RemoveListener(OnHoverExited);
        grab.selectEntered.RemoveListener(OnSelectEntered);
        grab.selectExited.RemoveListener(OnSelectExited);
    }

    // ---------- Mise en place ----------

    void EnsureCollider()
    {
        Collider col = GetComponent<Collider>();

        if (col is MeshCollider mc)
        {
            mc.convex = true;          // obligatoire avec un Rigidbody
            return;
        }
        if (col != null) return;

        // Pas de collider : on cree une boite qui englobe les rendus
        Renderer[] rs = GetComponentsInChildren<Renderer>();
        if (rs.Length == 0)
        {
            gameObject.AddComponent<BoxCollider>();
            return;
        }

        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);

        BoxCollider box = gameObject.AddComponent<BoxCollider>();
        Vector3 s = transform.lossyScale;
        box.center = transform.InverseTransformPoint(b.center);
        box.size = new Vector3(
            b.size.x / Mathf.Max(0.0001f, Mathf.Abs(s.x)),
            b.size.y / Mathf.Max(0.0001f, Mathf.Abs(s.y)),
            b.size.z / Mathf.Max(0.0001f, Mathf.Abs(s.z)));
    }

    void EnsureRigidbody()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = mass;
        rb.useGravity = true;
        rb.isKinematic = freezeUntilGrabbed;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void EnsureGrabInteractable()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (grab == null) grab = gameObject.AddComponent<XRGrabInteractable>();

        grab.movementType = useInstantaneous
            ? XRBaseInteractable.MovementType.Instantaneous
            : XRBaseInteractable.MovementType.VelocityTracking;
        grab.throwOnDetach = throwOnDetach;
        grab.selectMode = InteractableSelectMode.Single;
        grab.useDynamicAttach = true;   // l'objet se tient la ou la main le touche
    }

    // ---------- Evenements ----------

    void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (logEvents) Debug.Log($"[Grab] HOVER : {name} <- {args.interactorObject.transform.name}");
        if (highlightOnHover) SetTint(hoverColor, true);
    }

    void OnHoverExited(HoverExitEventArgs args)
    {
        if (logEvents) Debug.Log($"[Grab] HOVER FIN : {name}");
        if (highlightOnHover) SetTint(Color.white, false);
    }

    void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (logEvents) Debug.Log($"[Grab] SAISI : {name}");
        if (highlightOnHover) SetTint(Color.white, false);
        if (!useInstantaneous && rb != null) rb.isKinematic = false; // velocity tracking exige un corps dynamique
    }

    void OnSelectExited(SelectExitEventArgs args)
    {
        if (logEvents) Debug.Log($"[Grab] LACHE : {name}");
        if (freezeAgainOnRelease && rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    // ---------- Surbrillance ----------

    void SetTint(Color c, bool on)
    {
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            if (!on) { r.SetPropertyBlock(null); continue; }

            r.GetPropertyBlock(block);
            block.SetColor("_BaseColor", c);   // URP/Lit
            block.SetColor("_Color", c);       // Standard
            r.SetPropertyBlock(block);
        }
    }
}
