using UnityEngine;

public class Lista502 : MonoBehaviour
{
    [SerializeField] float n1;
    [SerializeField] float n2;
    [SerializeField] float n3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (n1 > n2 && n1 > n3)
        {
            print("n1 maior");
        }
        else if (n2 > n3 && n2 > n1)
        {
            print("n2 maior");
        }
        else if (n3 > n1 && n3 > n2)
        {
            print("n3 maior");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
