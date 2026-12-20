using UnityEngine;

public class Station1 : MonoBehaviour
{
    public GameManager gameManager;
    public StationProximity proximity;

    public int perguntaAtual = 1;
    public int respostasCertas = 0;
    public int respostasErradas = 0;
    public int errosPergunta1 = 0;
    public int errosPergunta2 = 0;
    public bool concluida = false;
    private bool feedbackAtivo = false;

    // Mostrar a pergunta atual no quadro
    public void MostrarPergunta()
    {
        feedbackAtivo = false;
        CancelInvoke(nameof(MostrarPergunta));

        if (concluida)
            return;

        if (perguntaAtual == 1)
        {
            gameManager.MostrarMensagem(
                "Estação 1 - Reconhecimento\n\n" +
                "Qual dos sólidos tem 6 faces quadradas?");
        }
        else if (perguntaAtual == 2)
        {
            gameManager.MostrarMensagem(
                "Estação 1 - Reconhecimento\n\n" +
                "Qual dos sólidos tem uma base quadrada\n" +
                "e 4 faces triangulares?");
        }
    }

    public void SelecionarObjeto(string objeto)
    {
        if (concluida || !proximity.jogadorPerto || feedbackAtivo)
            return;

        feedbackAtivo = true;

        // Verificar se a resposta está correta
        bool correto = (perguntaAtual == 1 && objeto == "Cube") || (perguntaAtual == 2 && objeto == "Pyramid");

        transform.Find(objeto).GetComponent<Feedback>().MostrarFeedback(correto);

        if (correto)
        {
            respostasCertas++;
            perguntaAtual++;

            Debug.Log("Resposta correta!");

            if (perguntaAtual > 2)
            {
                concluida = true;

                gameManager.MostrarMensagem(
                    "Estação 1 concluída!\n\n" +
                    "Respostas certas: " + respostasCertas + "\n" +
                    "Respostas erradas: " + respostasErradas + "\n\n" +
                    "Dirige-te à Estação 2.");
            }
            else
            {
                gameManager.MostrarMensagem("<color=green>Resposta correta!</color>\n\n" + "Muito bem!");

                Invoke(nameof(MostrarPergunta), 2f);
            }
        }
        else
        {
            respostasErradas++;
            Debug.Log("Resposta incorreta!");

            if (perguntaAtual == 1)
                errosPergunta1++;

            if (perguntaAtual == 2)
                errosPergunta2++;

            gameManager.MostrarMensagem("<color=red>Resposta incorreta!</color>\n\n" + "Tenta novamente.");

            Invoke(nameof(MostrarPergunta), 2f);
        }
    }
}