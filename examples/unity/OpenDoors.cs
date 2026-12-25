// OpenDoors.cs — opens every door of a Poly Molly prefab and closes it again, on a loop (Unity).
// Add it to the prefab's root. PolyMollyPart is added to each moving part by the package's postprocessor.
using UnityEngine;

public class OpenDoors : MonoBehaviour
{
    public string nameContains = "door";
    public float secondsPerSwing = 1f;
    PolyMolly.PolyMollyPart[] parts;

    void Start() => parts = GetComponentsInChildren<PolyMolly.PolyMollyPart>();

    void Update()
    {
        float t = 0.5f - 0.5f * Mathf.Cos(Time.time / secondsPerSwing * Mathf.PI);   // 0 → 1 → 0, smooth
        foreach (var p in parts)
            if (p.part.Contains(nameContains)) p.SetOpen(t);
    }
}
