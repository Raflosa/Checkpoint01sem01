using UnityEngine;

public class Lista408 : MonoBehaviour
{
    int nivelJogador = 5;
    int nivelInimigo = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (nivelJogador >= nivelInimigo)
        {
            print(" Pode lutar ");
        }
        else
        {
            print(" Muito perigoso ");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
