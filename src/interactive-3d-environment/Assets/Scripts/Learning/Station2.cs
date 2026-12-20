using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Station2 : MonoBehaviour
{
    public GameManager gameManager;
    public StationProximity proximity;

    public Transform placementPoint1;
    public Transform placementPoint2;

    public int perguntaAtual = 1;
    public int respostasCertas = 0;
    public int respostasErradas = 0;
    public int errosPergunta3 = 0;
    public int errosPergunta4 = 0;
    public bool concluida = false;

    public Transform objetoSelecionado;
    public float velocidadeRotacao = 45f;
    public float alturaHover = 0.04f;
    public float velocidadeHover = 2f;

    private Quaternion rotacaoOriginal;
    private Vector3 posicaoOriginal;
    private float tempoHover;
    private bool feedbackAtivo = false;

    void Update()
    {
        if (!proximity.jogadorPerto || concluida)
        {
            LimparSelecao();
            return;
        }

        if (objetoSelecionado != null)
        {
            objetoSelecionado.Rotate(0, velocidadeRotacao * Time.deltaTime, 0);

            tempoHover += Time.deltaTime;

            float altura = (1f - Mathf.Cos(tempoHover * velocidadeHover)) / 2f;

            objetoSelecionado.localPosition = posicaoOriginal + Vector3.up * altura * alturaHover;
        }
    }

    public void MostrarPergunta()
    {
        feedbackAtivo = false;
        CancelInvoke(nameof(MostrarPergunta));

        if (concluida)
            return;

        if (perguntaAtual == 1)
        {
            gameManager.MostrarMensagem(
                "Estação 2 - Classificação\n\n" +
                "Coloca um sólido com superfície curva\n" +
                "no tabuleiro I (esquerda).");
        }
        else if (perguntaAtual == 2)
        {
            gameManager.MostrarMensagem(
                "Estação 2 - Classificação\n\n" +
                "Coloca um sólido constituído apenas\n" +
                "por faces planas no tabuleiro II (direita).");
        }
    }

    public void SelecionarObjeto(string objeto)
    {
        if (!proximity.jogadorPerto || concluida || feedbackAtivo)
            return;

        LimparSelecao();

        objetoSelecionado = transform.Find(objeto);
        rotacaoOriginal = objetoSelecionado.localRotation;
        posicaoOriginal = objetoSelecionado.localPosition;
        tempoHover = 0f;
    }

    public void SelecionarTabuleiro(int tabuleiro)
    {
        if (!proximity.jogadorPerto || concluida || feedbackAtivo || objetoSelecionado == null)
            return;

        Transform objeto = objetoSelecionado;

        bool correto =
            (perguntaAtual == 1 && tabuleiro == 1 && (objeto.name == "Sphere" || objeto.name == "Cylinder"))
            ||
            (perguntaAtual == 2 && tabuleiro == 2 && (objeto.name == "Cube" || objeto.name == "Pyramid"));

        LimparSelecao();

        feedbackAtivo = true;

        objeto.GetComponent<Feedback>().MostrarFeedback(correto);

        if (correto)
        {
            respostasCertas++;

            Transform destino = tabuleiro == 1 ? placementPoint1 : placementPoint2;

            //colocar o solido sobre o fundo do tabuleiro
            Bounds limites = objeto.GetComponent<Renderer>().bounds;

            float altura = objeto.position.y - limites.min.y;

            objeto.position = destino.position + Vector3.up * altura;

            //impedir que o solido volte a ser selecionado
            objeto.GetComponent<XRSimpleInteractable>().enabled = false;

            perguntaAtual++;

            if (perguntaAtual > 2)
            {
                concluida = true;

                gameManager.MostrarResultados();
            }
            else
            {
                gameManager.MostrarMensagem(
                    "<color=green>Resposta correta!</color>\n\n" +
                    "Muito bem!");

                Invoke(nameof(MostrarPergunta), 2f);
            }
        }
        else
        {
            respostasErradas++;

            if (perguntaAtual == 1)
                errosPergunta3++;

            if (perguntaAtual == 2)
                errosPergunta4++;

            gameManager.MostrarMensagem(
                "<color=red>Resposta incorreta!</color>\n\n" +
                "Tenta novamente.");

            Invoke(nameof(MostrarPergunta), 2f);
        }
    }

    void LimparSelecao()
    {
        if (objetoSelecionado != null)
        {
            objetoSelecionado.localRotation = rotacaoOriginal;
            objetoSelecionado.localPosition = posicaoOriginal;
            objetoSelecionado = null;
        }
    }
}