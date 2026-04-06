using UnityEngine;

public class Jankenpo : MonoBehaviour
{
    int pedra = 1;
    int papel = 2;
    int tesoura = 3;

    [SerializeField] int jogador;

    int CPUjogada;

    int CPUpontos;
    int jogadorPontos;
    int pontuacaoAtual;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(" Regras: ");
        print(" 1- Escolha no painel entre pedra(1), papel(2) ou tesoura(3) ");
        print(" 2- Aperte qualquer tecla para começar a partida ");


        CPUjogada = Random.Range(1, 3);

    }

    // Update is called once per frame
    void Update()
    {
    
        if (Input.anyKeyDown)
        {
            if (CPUjogada == jogador)
            {
                print(" Empate !! ");
                print(" CPU escolheu o mesmo que você");
            }
            else if (jogador == 0)
            {
                print(" Escolha um número antes de começar ");
            }
            else if (CPUjogada == 1 && jogador == 3)
            {
                print(" CPU escolheu Pedra ");
                print(" Derrota (Pedra > Tesoura) !! ");

                CPUpontos++;
                print(" +1 ponto para CPU ");

                print(" Pontuação atual: Pontos CPU " + CPUpontos + " , Pontos jogador " + jogadorPontos);
            }
            else if (CPUjogada == 3 && jogador == 1)
            {
                print(" CPU escolheu tesoura ");
                print(" Vitória (Pedra > Tesoura) !! ");

                jogadorPontos++;
                print(" +1 ponto para jogador ");

                print(" Pontuação atual: Pontos CPU " + CPUpontos + " , Pontos jogador " + jogadorPontos);
            }
            else if (CPUjogada == 3 && jogador == 2)
            {
                print(" CPU escolheu Tesoura ");
                print(" Derrota (Tesoura > Papel) !! ");

                CPUpontos++;
                print(" +1 ponto para CPU ");

                print(" Pontuação atual: Pontos CPU " + CPUpontos + " , Pontos jogador " + jogadorPontos);
            }
            else if (CPUjogada == 2 && jogador == 3)
            {
                print(" CPU escolheu Papel ");
                print(" Vitória (Tesoura > Papel) !! ");

                jogadorPontos++;
                print(" +1 ponto para jogador ");

                print(" Pontuação atual: Pontos CPU " + CPUpontos + " , Pontos jogador " + jogadorPontos);
            }
            else if (CPUjogada == 2 && jogador == 1)
            {
                print(" CPU escolheu Papel ");
                print(" Derrota (Papel > Pedra) !! ");

                CPUpontos++;
                print(" +1 ponto para CPU ");

                print(" Pontuação atual: Pontos CPU " + CPUpontos + " , Pontos jogador " + jogadorPontos);
            }
            else if (CPUjogada == 1 && jogador == 2)
            {
                print(" CPU escolheu Pedra ");
                print(" Vitória (Papel > Pedra) !! ");

                jogadorPontos++;
                print(" +1 ponto para jogador ");

                print(" Pontuação atual: Pontos CPU " + CPUpontos + " , Pontos jogador " + jogadorPontos);
            }

            if (CPUpontos == 3)
            {
                print(" CPU venceu, você foi derrotado...");
            }
            else if (jogadorPontos == 3)
            {
                print(" Você venceu, vitória !! ");
            }


        }
    }
}
