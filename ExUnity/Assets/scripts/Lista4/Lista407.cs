using UnityEngine;

public class Lista407 : MonoBehaviour
{
    bool temChave = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (temChave == true)
        {
            print(" Porta aberta ");
        }
        else
        {
            print(" Porta trancada ");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
