using UnityEngine;

public class Lista506 : MonoBehaviour
{
    [SerializeField] int moedas;
    [SerializeField] int custoItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (moedas >= custoItem)
        {
            print("Compra realizada");
        }
        else
        {
            print("Moedas insuficientes");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
