using System;
using System.Collections.Generic;
using System.Linq;
using Basilica.Crafting;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ConstructionRecipeCardPrefabSetup
{
    private const string PrefabPath = "Assets/Prefabs/UI/ConstructionRecipeCard.prefab";

    private sealed class CardData
    {
        public ConstructionRecipeRow Row;
        public string Name;
        public Transform Parent;
        public int SiblingIndex;
        public bool Active;
        public CraftingRecipe Recipe;
        public ConstructionPieceCategory Category;
        public Sprite Silhouette;
        public string NameText;
        public string CostText;
        public string StatusText;
        public string ActionText;
        public RectTransform Rect;
    }

    [MenuItem("Tools/Vitruvio/Link recipe cards to shared prefab")]
    public static void LinkCards()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Exit Play Mode before linking recipe cards.");

        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/GameScene.unity")
            throw new InvalidOperationException("Open GameScene before linking recipe cards.");

        ConstructionRecipeRow[] rows = UnityEngine.Object.FindObjectsByType<ConstructionRecipeRow>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(row => row.gameObject.scene == scene && !row.IsRuntimeInstance)
            .ToArray();
        if (rows.Length == 0)
            throw new InvalidOperationException("No authored ConstructionRecipeRow cards were found in GameScene.");

        var data = rows.Select(Capture).ToArray();
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            EnsurePrefabFolder();
            prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(rows[0].gameObject, PrefabPath, InteractionMode.UserAction);
            if (prefab == null)
                throw new InvalidOperationException("Unity could not create the shared recipe card prefab.");
            AssetDatabase.SaveAssets();
        }

        if (prefab.GetComponent<ConstructionRecipeRow>() == null)
            throw new InvalidOperationException("The shared recipe card prefab has no ConstructionRecipeRow component.");

        int converted = 0;
        foreach (CardData card in data)
        {
            GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(card.Row.gameObject) as GameObject;
            if (sourcePrefab == prefab)
                continue;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, card.Parent);
            if (instance == null)
                throw new InvalidOperationException("Unity could not instantiate the shared recipe card prefab.");

            Undo.RegisterCreatedObjectUndo(instance, "Link shared recipe card prefab");
            instance.name = card.Name;
            instance.transform.SetSiblingIndex(card.SiblingIndex);
            CopyRectTransform(card.Rect, instance.transform as RectTransform);

            ConstructionRecipeRow row = instance.GetComponent<ConstructionRecipeRow>();
            row.recipe = card.Recipe;
            row.category = card.Category;
            if (row.silhouette != null)
                row.silhouette.sprite = card.Silhouette;
            if (row.nameText != null)
                row.nameText.text = card.NameText;
            if (row.costText != null)
                row.costText.text = card.CostText;
            if (row.statusText != null)
                row.statusText.text = card.StatusText;
            if (row.actionText != null)
                row.actionText.text = card.ActionText;

            instance.SetActive(card.Active);
            Undo.DestroyObjectImmediate(card.Row.gameObject);
            converted++;
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog(
            "Schede ricetta collegate",
            $"Creato/aggiornato il prefab condiviso e collegate {converted} schede. Modifica la grafica del prefab {PrefabPath} per aggiornare tutte le istanze.",
            "OK");
    }

    private static CardData Capture(ConstructionRecipeRow row)
    {
        return new CardData
        {
            Row = row,
            Name = row.gameObject.name,
            Parent = row.transform.parent,
            SiblingIndex = row.transform.GetSiblingIndex(),
            Active = row.gameObject.activeSelf,
            Recipe = row.recipe,
            Category = row.category,
            Silhouette = row.silhouette != null ? row.silhouette.sprite : null,
            NameText = row.nameText != null ? row.nameText.text : null,
            CostText = row.costText != null ? row.costText.text : null,
            StatusText = row.statusText != null ? row.statusText.text : null,
            ActionText = row.actionText != null ? row.actionText.text : null,
            Rect = row.transform as RectTransform
        };
    }

    private static void CopyRectTransform(RectTransform source, RectTransform destination)
    {
        if (source == null || destination == null)
            return;

        destination.anchorMin = source.anchorMin;
        destination.anchorMax = source.anchorMax;
        destination.pivot = source.pivot;
        destination.anchoredPosition3D = source.anchoredPosition3D;
        destination.sizeDelta = source.sizeDelta;
        destination.localRotation = source.localRotation;
        destination.localScale = source.localScale;
    }

    private static void EnsurePrefabFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/UI"))
            AssetDatabase.CreateFolder("Assets/Prefabs", "UI");
    }
}
