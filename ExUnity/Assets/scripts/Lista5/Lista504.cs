using UnityEngine;

public class Lista504 : MonoBehaviour
{
    [SerializeField] int pontuacao;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pontuacao >= 100)
        {
            print("Rank S");
        }
        else if (pontuacao >= 70)
        {
            print("Rank A");
        }
        else if (pontuacao >= 50)
        {
            print("Rank c");
        }
        else
        {
            print("Rank C");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
