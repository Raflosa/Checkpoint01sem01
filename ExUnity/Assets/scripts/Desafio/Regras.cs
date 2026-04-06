 using UnityEngine;

public class Regras : MonoBehaviour
{
    [SerializeField] private int numeroSecreto;
    [SerializeField] private int palpite;
    [SerializeField] private int ContadorTentativas;
    [SerializeField] private int limiteTentativas = 3;

    [SerializeField] private int nivel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (nivel == 1) 
        {
            numeroSecreto = Random.Range(1, 51);
            print(" Nível fácil !! 1 - 51 ");
        }
        else if (nivel == 2)
        {
            numeroSecreto = Random.Range(1, 101);
            print("  Nível médio !! 1 - 101 ");
        }
        else if (nivel == 3)
        {
            numeroSecreto = Random.Range(1, 501);
            print("  Nível difícil !! 1 - 501 ");
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {

            ContadorTentativas++;

            if (ContadorTentativas < limiteTentativas)
            {
                if (palpite > numeroSecreto)
                {
                    print(" Muito alto !!");

                    if (numeroSecreto >= 1 && numeroSecreto <= 50)
                    {
                        print(" Dica: O número está entre 1 e 50 ");
                    }
                    else 
                    {
                        print(" Dica: O número está entre 51 e 101 "); 
                    }
                }
                if (palpite < numeroSecreto)
                {
                    print(" Muito baixo !!");

                    if (numeroSecreto >= 1 && numeroSecreto <= 50)
                    {
                        print(" Dica: O número está entre 1 e 50 ");
                    }
                    else
                    {
                        print(" Dica: O número está entre 51 e 101 ");
                    }

                }
                else if (palpite == numeroSecreto)
                {
                    print(" Acertou !! Você usou " + ContadorTentativas + " Tentativas. ");
                }
            }
            else
            {
                print(" Game over!! Suas tentativas acabaram. ");
            }
        }
    }
}
