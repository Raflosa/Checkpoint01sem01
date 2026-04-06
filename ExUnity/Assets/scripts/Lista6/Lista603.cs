using UnityEngine;

public class Lista603 : MonoBehaviour
{
    [SerializeField] int HP;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (HP > 70)
        {
            if (HP == 100)
            {
                print("Vida cheia");
            }
            else
            {
                print("Vidade saúdavel");
            }
        }
        else
        {
            if (HP > 30)
            {
                print("Ferido");
            }
            else
            {
                print("Crítico");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
