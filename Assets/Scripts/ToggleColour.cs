using UnityEngine;

public class ToggleColour : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color firstColour = Color.white;
    [SerializeField] private Color secondColour = Color.red;
    [SerializeField] private string colourProperty = "_BaseColor";

    private MaterialPropertyBlock propertyBlock;
    private int colourPropertyId;
    private bool showingSecondColour;

    private void Awake()
    {
        colourPropertyId = Shader.PropertyToID(colourProperty);
        propertyBlock = new MaterialPropertyBlock();
        ApplyColour(firstColour);
    }

    public void Toggle()
    {
        showingSecondColour = !showingSecondColour;
        ApplyColour(showingSecondColour ? secondColour : firstColour);
    }

    private void ApplyColour(Color colour)
    {
        targetRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor(colourPropertyId, colour);
        targetRenderer.SetPropertyBlock(propertyBlock);
    }
}
