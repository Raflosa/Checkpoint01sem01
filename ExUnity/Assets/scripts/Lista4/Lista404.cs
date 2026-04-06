using UnityEngine;

public class Lista404 : MonoBehaviour
{
    private float velocidade = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (velocidade > 10)
        {
            print(" Muito rápido! ");
        }
        else
        {
            print(" Velocidade normal ");
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
