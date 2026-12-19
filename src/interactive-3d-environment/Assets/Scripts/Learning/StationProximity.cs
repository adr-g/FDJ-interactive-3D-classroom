using UnityEngine;

public class StationProximity : MonoBehaviour
{
    public Transform playerCamera;
    public GameObject guidanceVFX;
    public Station1 station1;
    public float distanciaAtivacao = 1f;

    public bool jogadorPerto = false;

    void Update()
    {
        //desativar o vfx se a estação estiver concluída
        if (station1.concluida)
        {
            guidanceVFX.SetActive(false);
            return;
        }

        // Calcular a dist sem considerar a altura
        Vector3 jogador = playerCamera.position;
        Vector3 zona = transform.position;

        jogador.y = 0;
        zona.y = 0;

        bool perto = Vector3.Distance(jogador, zona) <= distanciaAtivacao;

        guidanceVFX.SetActive(!perto);

        //mostrar a pergunta quando o jogador entra na zona
        if (perto && !jogadorPerto)
        {
            station1.MostrarPergunta();
        }

        jogadorPerto = perto;
    }
}