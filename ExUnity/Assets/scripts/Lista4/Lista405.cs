using UnityEngine;

public class Lista405 : MonoBehaviour
{
    [SerializeField] private int energia = 30;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (energia < 20)
        {
            print(" Sem energia suficiente ");
        }
        else
        {
            print(" Energia suficiente ");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
