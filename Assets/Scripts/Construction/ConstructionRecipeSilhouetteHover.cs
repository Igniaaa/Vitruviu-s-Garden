using UnityEngine;
using UnityEngine.EventSystems;

public sealed class ConstructionRecipeSilhouetteHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private ConstructionRecipeRow row;
    private ConstructionUI owner;

    public void Bind(ConstructionRecipeRow recipeRow, ConstructionUI ui)
    {
        row = recipeRow;
        owner = ui;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (row != null && row.recipe != null)
            owner?.ShowRecipeTooltip(row.recipe, eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData) => owner?.HideRecipeTooltip();

    private void OnDisable() => owner?.HideRecipeTooltip();
}
