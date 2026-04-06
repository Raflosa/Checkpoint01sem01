using UnityEngine;

public class Lista412 : MonoBehaviour
{
    bool temArma = true;
    bool temMunicao = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (temArma && temMunicao)
        {
            print("Pode atirar");
        }
        else
        {
            print("Não pode atirar");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
