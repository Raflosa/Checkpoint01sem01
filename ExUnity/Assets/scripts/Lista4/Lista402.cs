using UnityEngine;

public class Lista402 : MonoBehaviour
{
    [SerializeField] private int dano = 10;
    [SerializeField] private int vida = 60;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (vida >= 50)
        {
            print(" O personagem está bem ");
        }
        else
        {
            print(" Cuidado! ");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
