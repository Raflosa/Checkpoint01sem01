using Unity.VisualScripting;
using UnityEngine;

public class Desafio2Regras : MonoBehaviour
{

    [SerializeField] int jogadorVida = 2;
    [SerializeField] int jogadorAtaque = 2 ;
    [SerializeField] int jogadorDefesa = 1;

    [SerializeField] int CPUVida;
    [SerializeField] int CPUAtaque;
    [SerializeField] int CPUDefesa;

    [SerializeField] int pontos;

    [SerializeField] int dado1;
    [SerializeField] int dado2;

    [SerializeField] int dano;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         
        pontos = 5;
        CPUVida = Random.Range(1, pontos);
            
        pontos = pontos - CPUVida;
        CPUAtaque = Random.Range(1, pontos);

        pontos = pontos - CPUAtaque;
        CPUDefesa = pontos;


    }

    
    void Update()
    {
        // A cada turno
        dado1 = Random.Range(1, 7);
        if (dado1 % 2 == 0)
        {
            print(" Turno de ATAQUE ");

        }
        else
        {
            print(" Turno de DEFESA ");
        }

        dado2 = Random.Range(1, 7);

        
    }

    
}

