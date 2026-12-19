using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text quadro;
    public Station1 station1;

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
}