using UnityEngine;

public class Lista410 : MonoBehaviour
{
    float tempo = 120f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (tempo <= 0)
        {
            print("Tempo esgotado");
        }
        else
        {
            print(" Ainda da tempo! ");
        }
    }
}



   