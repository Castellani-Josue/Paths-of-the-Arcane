using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SpiralStairGenerator : MonoBehaviour
{
    [Header("Stair Settings")]
    public int stepCount = 20;           // Nombre de marches
    public float stepHeight = 0.2f;      // Hauteur d’une marche
    public float stepWidth = 1.4f;       // Largeur (X)
    public float stepDepth = 0.5f;       // Profondeur (Z)
    public float radius = 1.5f;          // Distance du pivot
    public float anglePerStep = 15f;     // Rotation Y par marche

    [Header("Optional")]
    public Material stepMaterial;        // Matériau à appliquer

    public void Generate()
    {
        // Supprime les anciennes marches
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        // Création des marches
        for (int i = 0; i < stepCount; i++)
        {
            GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
            step.name = "Step_" + i;

            step.transform.parent = transform;

            // Position
            float angleRad = Mathf.Deg2Rad * (i * anglePerStep);
            float x = Mathf.Sin(angleRad) * radius;
            float z = Mathf.Cos(angleRad) * radius;

            step.transform.localPosition = new Vector3(x, i * stepHeight, z);

            // Rotation
            step.transform.localRotation = Quaternion.Euler(0, i * anglePerStep, 0);

            // Scale (taille)
            step.transform.localScale = new Vector3(stepWidth, stepHeight, stepDepth);

            // Matériau optionnel
            if (stepMaterial != null)
                step.GetComponent<Renderer>().material = stepMaterial;
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(SpiralStairGenerator))]
public class SpiralStairGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SpiralStairGenerator gen = (SpiralStairGenerator)target;

        if (GUILayout.Button("Generate Staircase"))
        {
            gen.Generate();
        }
    }
}
#endif
