using UnityEngine;

public class CambioCoche : MonoBehaviour
{
    public GameObject coche1;
    public GameObject coche2;
    public GameObject coche3;

    void Start()
    {
        coche1.SetActive(true);
        coche2.SetActive(false);
        coche3.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            coche1.SetActive(true);
            coche2.SetActive(false);
            coche3.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            coche1.SetActive(false);
            coche2.SetActive(true);
            coche3.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            coche1.SetActive(false);
            coche2.SetActive(false);
            coche3.SetActive(true);
        }
    }
}