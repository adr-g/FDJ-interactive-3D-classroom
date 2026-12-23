using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text quadro;
    public Station1 station1;
    public Station2 station2;

    public int EstacaoAtiva => station2.concluida ? 0 : station1.concluida ? 2 : 1;

    void Start()
    {
        MostrarMissao();
    }

    public void MostrarMissao()
    {
        quadro.text = "Geometria 3D\n" +
            "Bem-vindo à sala de aula!\n\n" +
            "Completa os dois desafios de geometria.\n\n" +
            "Dirige-te à Estação 1.";
    }

    public void MostrarMensagem(string mensagem)
    {
        quadro.text = mensagem;
    }

    public void MostrarResultados()
    {
        int certas = station1.respostasCertas + station2.respostasCertas;

        int erradas = station1.respostasErradas + station2.respostasErradas;

        int maxErros = Mathf.Max(station1.errosPergunta1, station1.errosPergunta2, station2.errosPergunta3, station2.errosPergunta4);

        string rever = "";

        if (station1.errosPergunta1 >= 2)
            rever += "Características do cubo\n";

        if (station1.errosPergunta2 >= 2)
            rever += "Características da pirâmide\n";

        if (station2.errosPergunta3 >= 2)
            rever += "Superfícies curvas\n";

        if (station2.errosPergunta4 >= 2)
            rever += "Faces planas\n";

        if (rever == "")
            rever = "Parabéns! Demonstraste bons conhecimentos.";
        else
            rever = "Conteúdos a rever:\n" + rever;

        MostrarMensagem(
        "<color=green>Missão concluída!</color>\n\n" +
        "Estação 1: " + station1.respostasCertas + "/2 | Estação 2: " + station2.respostasCertas + "/2\n\n" +
        "Respostas certas: " + certas + " | Respostas erradas: " + erradas + "\n\n" +
        rever + "\n" +
        "Seleciona o relógio para recomeçar.");
    }

    public void ReiniciarExperiencia()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}