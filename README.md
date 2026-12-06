# TP2 Modélisation Géométrique - Ouverture et sauvegarde de fichiers OFF

Ce dépôt contient les scripts C# réalisés sur Unity dans le cadre du TP2 de modélisation géométrique.
L'objectif étant d'importer, manipuler et exporter des maillages 3D au format ASCII `.off` directement par le code, sans passer par les outils d'import natifs du moteur.

## Fonctionnalités implémentées
L'ensemble de la logique géométrique est regroupé dans la classe `OffMesh` (`Assets\MyAssets\Scripts\OffMesh.cs`) et piloté depuis la scène via le composant `TP2Script` (`Assets\MyAssets\Scripts\TP2Script.cs`), configurable directement depuis l'Inspecteur.

Exercice 1 : Chargement du maillage (`OffMesh.Load`)
- Définition d'une structure de données adaptée au format `.off` (`vertices`, `triangles`, `faceNormals`).
- Lecture et chargement des coordonnées des sommets et des indices de facettes triangulaires à partir du chemin `filePath` (ex. `MyAssets/Off_Meshes/buddha.off`).

Exercice 2 : Centre de gravité (`OffMesh.Center`)
- Calcul du centre de gravité du maillage (moyenne des positions de l'ensemble des sommets).
- Recentrage du maillage autour de l'origine `(0, 0, 0)` activable via le booléen `centerMesh`.

Exercice 3 : Normalisation (`OffMesh.Normalize`)
- Recherche de la plus grande coordonnée en valeur absolue sur les axes X, Y et Z.
- Division de toutes les coordonnées par cette valeur (option `normalizeMesh`) afin de ramener le maillage dans l'intervalle `[-1, 1]`.

Exercice 4 : Calcul des normales (`OffMesh.ComputeNormals`)
- Calcul des normales en chaque triangle par produit vectoriel normalisé des arêtes.
- Moyenne des normales aux sommets et application sur le `Mesh` Unity (option `computeNormals`) afin d'observer le rendu de l'éclairage.

Exercice 5 : Export du maillage (`OffMesh.RemoveFaces` & `OffMesh.Save`)
- Suppression de `facesToRemove` faces du maillage ainsi que des sommets devenus inutilisés, avec réindexation complète des triangles restants.
- Sauvegarde du maillage modifié au format `.off` vers `exportPath` lorsque `exportModified` est coché, permettant la vérification du résultat sous MeshLab.

## Aperçu du résultat (Exercice 5)

Test de suppression de faces et de nettoyage des sommets devenus inutilisés sur le modèle `buddha.off` avec `facesToRemove = 5000`, puis visualisation dans MeshLab :

| Maillage original (`buddha.off`) | Maillage exporté (`export.off`) |
| :---: | :---: |
| ![Maillage original](Docs/buddha_original.png) | ![Maillage exporté](Docs/buddha_export.png) |
| **Sommets :** 13 295<br>**Faces :** 26 999 | **Sommets :** 11 023 (-2 272)<br>**Faces :** 21 999 (-5 000) |

Le fichier exporté reste valide et exploitable dans MeshLab : les 5 000 dernières faces ont été retirées, les 2 272 sommets orphelins associés ont été supprimés et les indices des triangles restants ont été recalculés en conséquence.

## Prérequis et installation
- Moteur : Unity 6000.3.25f1 (Unity 6) recommandée
- Visualiseur externe (optionnel) : MeshLab pour contrôler les fichiers `.off` exportés

## Lancer le projet sur votre machine
1. Cloner ce dépôt
```bash
git clone <https://github.com/VEli0t/modelisation-geometrique-TP2>
```
2. Ouvrir le projet via Unity Hub
3. Ouvrir la scène principale dans le dossier `Assets\Scenes\SampleScene.unity`
4. Lancer le mode Play

## Auteur
- VEYRET Eliot - Master2 informatique GAMAGORA - Université Lumière Lyon 2
