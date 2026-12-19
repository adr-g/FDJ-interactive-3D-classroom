using UnityEngine;

public class Feedback : MonoBehaviour
{
    public Material materialCorreto;
    public Material materialErrado;

    private Renderer objetoRenderer;
    private Material materialOriginal;

    void Awake()
    {
        objetoRenderer = GetComponent<Renderer>();
        materialOriginal = objetoRenderer.sharedMaterial;
    }

    public void MostrarFeedback(bool correto)
    {
        CancelInvoke(nameof(RestaurarMaterial));

        objetoRenderer.sharedMaterial = correto ? materialCorreto : materialErrado;

        Invoke(nameof(RestaurarMaterial), 2f);
    }

    void RestaurarMaterial()
    {
        objetoRenderer.sharedMaterial = materialOriginal;
    }
}