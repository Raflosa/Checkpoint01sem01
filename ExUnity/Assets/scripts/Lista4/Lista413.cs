using UnityEngine;

public class Lista413 : MonoBehaviour
{
    bool temChave = false;
    bool portaDestravada = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (temChave || portaDestravada)
        {
            print("Acesso permitido");
        }
        else
        {
            print("Acesso negado");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
