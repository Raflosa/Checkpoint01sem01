using UnityEngine;

public class Lista204 : MonoBehaviour
{
    [SerializeField] int Parte1MinGastos = 12;
    [SerializeField] int Parte2MinGastos = 18;
    [SerializeField] int Parte3MinGastos = 9;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int TotalMinGastos = Parte1MinGastos + Parte2MinGastos + Parte3MinGastos;
        print(" O tempo total da missão foi de: " + TotalMinGastos);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
