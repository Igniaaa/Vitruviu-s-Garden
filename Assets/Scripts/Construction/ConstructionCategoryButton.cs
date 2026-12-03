using Basilica.Crafting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ConstructionCategoryButton : MonoBehaviour
{
    public ConstructionPieceCategory category;
    public Button button;
    public Image background;
    public TMP_Text label;

    [Header("Aspetto modificabile nell'Inspector")]
    [Tooltip("Colore di sfondo quando questa categoria è selezionata.")]
    [SerializeField] private Color selectedBackground = new Color(.91f, .68f, .32f);
    [Tooltip("Colore di sfondo quando questa categoria non è selezionata.")]
    [SerializeField] private Color idleBackground = new Color(.12f, .16f, .17f);
    [Tooltip("Colore del testo quando questa categoria è selezionata.")]
    [SerializeField] private Color selectedText = new Color(.065f, .085f, .09f);
    [Tooltip("Colore del testo quando questa categoria non è selezionata.")]
    [SerializeField] private Color idleText = new Color(.94f, .91f, .82f);
    private ConstructionUI owner;

    public void Bind(ConstructionUI ui)
    {
        owner = ui;
        button.onClick.RemoveListener(Select);
        button.onClick.AddListener(Select);
    }

    public void Refresh(ConstructionPieceCategory selected)
    {
        bool active = category == selected;
        background.color = active ? selectedBackground : idleBackground;
        label.color = active ? selectedText : idleText;
    }

    private void Select() => owner.SelectCategory(category);
}
