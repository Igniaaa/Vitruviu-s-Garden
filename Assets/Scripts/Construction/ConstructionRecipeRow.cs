using System.Linq;
using Basilica.Crafting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ConstructionRecipeRow : MonoBehaviour
{
    public CraftingRecipe recipe;
    public ConstructionPieceCategory category;
    public Image silhouette;
    public TMP_Text nameText, costText, statusText, actionText;
    public Button craftButton;
    public Color availableColor = new Color(.36f, .81f, .64f);
    public Color blockedColor = new Color(.91f, .68f, .32f);
    public Color craftedSilhouetteColor = new Color(.36f, .81f, .64f);
    private ConstructionSystem system;
    private ConstructionUI owner;
    private bool runtimeInstance;
    private string availabilityText;
    private Color availabilityColor;

    public bool IsRuntimeInstance => runtimeInstance;

    public void MarkRuntimeInstance() => runtimeInstance = true;

    public void Bind(ConstructionSystem owner, ConstructionUI ui)
    {
        system = owner;
        this.owner = ui;
        if (silhouette != null)
        {
            silhouette.raycastTarget = true;
            var hover = silhouette.GetComponent<ConstructionRecipeSilhouetteHover>();
            if (hover == null) hover = silhouette.gameObject.AddComponent<ConstructionRecipeSilhouetteHover>();
            hover.Bind(this, ui);
        }
        craftButton.onClick.RemoveListener(Craft);
        craftButton.onClick.AddListener(Craft);
    }

    public void Refresh() => Refresh(category);

    public void Refresh(ConstructionPieceCategory selectedCategory)
    {
        bool offered = recipe != null && system.Recipes.Contains(recipe) && category == selectedCategory;
        gameObject.SetActive(offered);
        if (!offered) return;
        silhouette.color = system.HasCrafted(recipe) ? craftedSilhouetteColor : Color.white;
        nameText.text = recipe.displayName;
        costText.text = recipe.costs == null ? "Ricetta non configurata" : string.Join("    ", recipe.costs.Select(c =>
            c.material != null ? c.material.displayName + " " + system.Inventory.Count(c.material) + "/" + c.quantity : "Materiale mancante"));
        bool can = system.CanCraft(recipe, out string reason);
        availabilityText = can ? "Ancora da produrre: " + system.Remaining(recipe) : reason;
        availabilityColor = can ? availableColor : blockedColor;
        statusText.text = availabilityText;
        statusText.color = availabilityColor;
        craftButton.interactable = can;
        actionText.text = "CREA  " + recipe.minimumHits + "/" + recipe.noteCount;
    }

    private void OnDisable() => owner?.HideRecipeTooltip();

    private void Craft() => system.BeginCraft(recipe);
}
