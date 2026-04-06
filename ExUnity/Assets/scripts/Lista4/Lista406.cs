using UnityEngine;

public class Lista406 : MonoBehaviour
{
    int danoBase = 10;
    bool critico = true;
    /*
     * Se for crítico, multiplique o dano por 2.
     */
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (critico)
        {
            int DanoCritico = danoBase * 2;
            print(" Dano Crítico: " + DanoCritico);
        }
        else
        {
            print(" Dano Normal: " + danoBase);
        }
            
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
