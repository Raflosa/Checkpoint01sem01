using UnityEngine;

public class Lista409 : MonoBehaviour
{
    [SerializeField] private int moedas = 50;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (moedas >= 100)
        {
            print(" Pode comprar item ");

        }
        else
        {
            print(" Moedas insuficientes :p ");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
