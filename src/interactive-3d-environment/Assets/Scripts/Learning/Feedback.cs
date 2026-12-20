using UnityEngine;

public class Feedback : MonoBehaviour
{
    public Material materialCorreto;
    public Material materialErrado;

    private Renderer objetoRenderer;
    private Material materialOriginal;

    public AudioClip somCorreto;
    public AudioClip somErrado;

    void Awake()
    {
        objetoRenderer = GetComponent<Renderer>();
        materialOriginal = objetoRenderer.sharedMaterial;
    }

    public void MostrarFeedback(bool correto)
    {
        CancelInvoke(nameof(RestaurarMaterial));

        objetoRenderer.sharedMaterial = correto ? materialCorreto : materialErrado;

        GetComponent<AudioSource>().PlayOneShot(correto ? somCorreto : somErrado);

        Invoke(nameof(RestaurarMaterial), 2f);
    }

    void RestaurarMaterial()
    {
        objetoRenderer.sharedMaterial = materialOriginal;
    }
}