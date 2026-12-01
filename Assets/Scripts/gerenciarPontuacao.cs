using UnityEngine;

public class gerenciarPontuacao : MonoBehaviour
{
    private int pontos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AdicionarPontos(int quantidade)
    {
        pontos += quantidade;
        Debug.Log("Pontuação: " +  pontos);
    }
}
