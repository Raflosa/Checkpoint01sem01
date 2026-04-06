using UnityEngine;

public class Lista510 : MonoBehaviour
{
    [SerializeField] int vidaJogador;
        [SerializeField] int vidaInimigo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (vidaJogador == 0 && vidaInimigo == 0)
        {
            print("Combate em andamento");
        }
        else if (vidaJogador <= 0)
        {
            print("Jogador derrotado");
        }
        else if ( vidaInimigo <= 0)
        {
            print("Inimigo derrotado");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
