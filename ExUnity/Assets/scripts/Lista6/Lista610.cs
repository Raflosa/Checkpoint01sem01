using UnityEngine;

public class Lista610 : MonoBehaviour
{
    [SerializeField] int pontuação;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pontuação > 1000)
        {
            if (pontuação > 2000)
            {
                print("S+");
            }
            else
            {
                print("S");
            }
        }
        else
        {
            if (pontuação > 500)
            {
                print("A");
            }
            else
            {
                print("B");
            }
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
