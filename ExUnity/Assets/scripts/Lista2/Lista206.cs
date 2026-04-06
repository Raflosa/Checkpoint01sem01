using UnityEngine;

public class Lista206 : MonoBehaviour
{
    [SerializeField] int distancia = 120;
    [SerializeField] int tempo = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int velocidade = distancia / tempo;
        print(" A velocidade média do personagem é: " + velocidade);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
