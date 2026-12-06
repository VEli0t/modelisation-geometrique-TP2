using System.IO;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TP2Script : MonoBehaviour
{
    public string filePath = "MyAssets/Off_Meshes/buddha.off";

    public bool centerMesh = true;
    public bool normalizeMesh = true;
    public bool computeNormals = true;

    [Header("Exercice 5 - Export")]
    public bool exportModified = false;
    public int facesToRemove = 500;
    public string exportPath = "MyAssets/Off_Meshes/export.off";

    void Start()
    {
        OffMesh off = new OffMesh();

        // Ex 1 : Chargement
        off.Load(Path.Combine(Application.dataPath, filePath));

        // Ex 2 : Centrage
        if (centerMesh)
            off.Center();

        // Ex 3 : Normalisation
        if (normalizeMesh)
            off.Normalize();

        // Ex 5 : Suppression de faces et sauvegarde
        if (exportModified)
        {
            off.RemoveFaces(facesToRemove);
            off.Save(Path.Combine(Application.dataPath, exportPath));
            Debug.Log("Fichier exporté : " + exportPath);
        }

        // Ex 4 : Normales
        if (computeNormals)
            off.ComputeNormals();

        // Affichage dans Unity
        GetComponent<MeshFilter>().mesh = off.ToUnityMesh(computeNormals);
    }
}