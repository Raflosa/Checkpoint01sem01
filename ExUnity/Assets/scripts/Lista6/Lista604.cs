using UnityEngine;

public class Lista604 : MonoBehaviour
{
    [SerializeField] int força;
    [SerializeField] int mana;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (força > 70)
        {
            if (mana > 50)
            {
                print("Paladino");
            }
            else
            {
                print("Arqueiro");
            }
        }
        else
        {
            if (mana > 70)
            {
                print("Mago");
            }
            else
            {
                print("Arqueiro");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
