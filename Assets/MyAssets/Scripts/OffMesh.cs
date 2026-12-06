using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public class OffMesh
{
    // debut exercice 1 : Structure de données
    public List<Vector3> vertices = new List<Vector3>();
    public List<int> triangles = new List<int>();
    public List<Vector3> faceNormals = new List<Vector3>();

    // Exercice 1 : Chargement du fichier .off
    public void Load(string path)
    {
        vertices.Clear();
        triangles.Clear();

        string[] lines = File.ReadAllLines(path);
        char[] sep = { ' ', '\t' };

        // Ligne 0 = "OFF", ligne 1 = nbSommets nbFaces nbAretes(=0 ici)
        string[] header = lines[1].Split(sep, StringSplitOptions.RemoveEmptyEntries);
        int nbVertices = int.Parse(header[0]);
        int nbFaces = int.Parse(header[1]);

        int index = 2;

        // Lecture des sommets
        for (int i = 0; i < nbVertices; i++)
        {
            string[] parts = lines[index++].Split(sep, StringSplitOptions.RemoveEmptyEntries);
            float x = float.Parse(parts[0], CultureInfo.InvariantCulture);
            float y = float.Parse(parts[1], CultureInfo.InvariantCulture);
            float z = float.Parse(parts[2], CultureInfo.InvariantCulture);
            vertices.Add(new Vector3(x, y, z));
        }

        // Lecture des faces triangulaires
        for (int i = 0; i < nbFaces; i++)
        {
            string[] parts = lines[index++].Split(sep, StringSplitOptions.RemoveEmptyEntries);
            triangles.Add(int.Parse(parts[1]));
            triangles.Add(int.Parse(parts[2]));
            triangles.Add(int.Parse(parts[3]));
        }
    }

    // Exercice 2 : Centre de gravité et centrage
    public void Center()
    {
        // Centre de gravité
        Vector3 center = Vector3.zero;
        for (int i = 0; i < vertices.Count; i++)
        {
            center += vertices[i];
        }
        center /= vertices.Count;

        // Centrage
        for (int i = 0; i < vertices.Count; i++)
        {
            vertices[i] -= center;
        }
    }

    // Exercice 3 : Normalisation entre -1 et 1
    public void Normalize()
    {
        float maxCoord = 0f;
        for (int i = 0; i < vertices.Count; i++)
        {
            maxCoord = Mathf.Max(maxCoord, Mathf.Abs(vertices[i].x));
            maxCoord = Mathf.Max(maxCoord, Mathf.Abs(vertices[i].y));
            maxCoord = Mathf.Max(maxCoord, Mathf.Abs(vertices[i].z));
        }

        if (maxCoord == 0f) return;

        for (int i = 0; i < vertices.Count; i++)
        {
            vertices[i] /= maxCoord;
        }
    }

    // Exercice 4 : Calcul des normales par triangle
    public void ComputeNormals()
    {
        faceNormals.Clear();
        for (int i = 0; i < triangles.Count; i += 3)
        {
            Vector3 v0 = vertices[triangles[i]];
            Vector3 v1 = vertices[triangles[i + 1]];
            Vector3 v2 = vertices[triangles[i + 2]];

            Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;
            faceNormals.Add(normal);
        }
    }

    // Exercice 5 pt1 : Suppression de n faces + sommets inutilisés
    public void RemoveFaces(int n)
    {
        int nbFaces = triangles.Count / 3;
        n = Mathf.Clamp(n, 0, nbFaces);
        triangles.RemoveRange(triangles.Count - n * 3, n * 3);

        // On repère les sommets encore utilisés
        bool[] used = new bool[vertices.Count];
        for (int i = 0; i < triangles.Count; i++)
        {
            used[triangles[i]] = true;
        }

        // On reconstruit la liste des sommets et on garde les nouveaux indices
        List<Vector3> newVertices = new List<Vector3>();
        int[] newIndex = new int[vertices.Count];
        for (int i = 0; i < vertices.Count; i++)
        {
            if (used[i])
            {
                newIndex[i] = newVertices.Count;
                newVertices.Add(vertices[i]);
            }
        }

        // On met à jour les indices dans les triangles
        for (int i = 0; i < triangles.Count; i++)
        {
            triangles[i] = newIndex[triangles[i]];
        }

        vertices = newVertices;
    }

    // Exercice 5 pt2 : Export au format .off
    public void Save(string path)
    {
        using (StreamWriter sw = new StreamWriter(path))
        {
            sw.WriteLine("OFF");
            sw.WriteLine($"{vertices.Count} {triangles.Count / 3} 0");

            for (int i = 0; i < vertices.Count; i++)
            {
                Vector3 v = vertices[i];
                sw.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", v.x, v.y, v.z));
            }

            for (int i = 0; i < triangles.Count; i += 3)
            {
                sw.WriteLine($"3 {triangles[i]} {triangles[i + 1]} {triangles[i + 2]}");
            }
        }
    }

    // Création du Mesh Unity pour l'affichage
    public Mesh ToUnityMesh(bool useNormals)
    {
        Mesh mesh = new Mesh();
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();

        if (useNormals && faceNormals.Count > 0)
        {
            // Moyenne des normales de triangles par sommet pour l'éclairage Unity
            Vector3[] vertexNormals = new Vector3[vertices.Count];
            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector3 n = faceNormals[i / 3];
                vertexNormals[triangles[i]] += n;
                vertexNormals[triangles[i + 1]] += n;
                vertexNormals[triangles[i + 2]] += n;
            }

            for (int i = 0; i < vertexNormals.Length; i++)
            {
                vertexNormals[i].Normalize();
            }

            mesh.normals = vertexNormals;
        }

        mesh.RecalculateBounds();
        return mesh;
    }
}