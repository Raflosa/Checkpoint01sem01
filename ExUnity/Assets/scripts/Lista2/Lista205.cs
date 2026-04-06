using UnityEngine;

public class Lista205 : MonoBehaviour
{
    [SerializeField] int BronzeValor = 1;
    [SerializeField] int PrataValor = 5;
    [SerializeField] int OuroValor = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(" O valor total de moedas coletadas é: " + (BronzeValor * 12) + (PrataValor * 8) + (OuroValor * 10)); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
