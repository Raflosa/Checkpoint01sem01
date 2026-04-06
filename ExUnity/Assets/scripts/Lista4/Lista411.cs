using UnityEngine;

public class Lista411 : MonoBehaviour
{
    bool estaNoChao = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (estaNoChao)
        {
            print("Pode pular");
        }
        else
        {
            print("Não pode pular");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
