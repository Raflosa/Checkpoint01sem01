using UnityEngine;

public class Lista207 : MonoBehaviour
{
    [SerializeField] int VidaTotal = 150;
    [SerializeField] int AtaqueInimigo1 = 20;
    [SerializeField] int AtaqueInimigo2 = 35;
    [SerializeField] int AtaqueInimigo3 = 15;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int VidaRestante = VidaTotal - (AtaqueInimigo1 + AtaqueInimigo2 + AtaqueInimigo3);
        print(" A vida restante do personagem é: " + VidaRestante);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
