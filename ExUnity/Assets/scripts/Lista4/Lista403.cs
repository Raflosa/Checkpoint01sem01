using UnityEngine;

public class Lista403 : MonoBehaviour
{
    public int pontos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pontos >= 100)
        {
            print(" Você venceu!");
        }
        else
        {
            print(" Você perdeu! ");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
