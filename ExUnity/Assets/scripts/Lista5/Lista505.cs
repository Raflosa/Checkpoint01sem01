using UnityEngine;

public class Lista505 : MonoBehaviour
{
    [SerializeField] float velocidade;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (velocidade > 10)
        {
            print("Muito rápido");
        }
        else if (velocidade > 5 && velocidade < 10)
        {
            print("Velocidade média");
        }
        else if (velocidade < 5)
        {
            print("Muito lento");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
