using UnityEngine;

public class StationProximity : MonoBehaviour
{
    public Transform playerCamera;
    public GameObject guidanceVFX;
    public GameManager gameManager;
    public int numeroEstacao = 1;
    public float distanciaAtivacao = 1f;

    public bool jogadorPerto = false;

    void Update()
    {
        //desativar o vfx se a estação estiver concluída
        if (gameManager.EstacaoAtiva != numeroEstacao)
        {
            guidanceVFX.SetActive(false);
            jogadorPerto = false;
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
            if (numeroEstacao == 1)
            {
                gameManager.station1.MostrarPergunta();
            }
            else if (numeroEstacao == 2)
            {
                gameManager.station2.MostrarPergunta();
            }

        }

        jogadorPerto = perto;
    }
}