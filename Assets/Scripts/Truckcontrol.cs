using System;
using UnityEngine;
using TMPro;

public class Truckcontrol : MonoBehaviour
{
    public float velocidadAvance = 10f;
    public float velocidadRetroceso = 5f;
    public float velocidadLateral = 3f;
    public int potenciaTurbo = 2;
    private bool juegoTerminado = false;

    public int puntos = 0;
    public int especiales = 0;

    public TMP_Text textoPuntos;
    public TMP_Text textoEspeciales;
    public TMP_Text textoFinal;

    public Transform ruedaTraseraIzquierda;
    public Transform ruedaTraseraDerecha;
    public Transform ruedaDelanteraIzquierda;
    public Transform ruedaDelanteraDerecha;

    public float velocidadGiroRuedas = 300f;

    void Start()
    {
        ActualizarHUD();
    }

    void Update()
    {
        bool moviendose = false;

        if (juegoTerminado)
        {
            return;
        }

        // Avanzar
        if (Input.GetKey(KeyCode.W))
        {
            if (Input.GetKey(KeyCode.Space))
            {
                transform.Translate(-velocidadAvance * potenciaTurbo * Time.deltaTime, 0, 0, Space.World);
            }
            else
            {
                transform.Translate(-velocidadAvance * Time.deltaTime, 0, 0, Space.World);
            }

            moviendose = true;
        }

        // Retroceder
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(velocidadRetroceso * Time.deltaTime, 0, 0, Space.World);
            moviendose = true;
        }

        // Izquierda
        if (moviendose && Input.GetKey(KeyCode.A))
        {
            transform.Translate(0, 0, -velocidadLateral * Time.deltaTime, Space.World);
        }

        // Derecha
        if (moviendose && Input.GetKey(KeyCode.D))
        {
            transform.Translate(0, 0, velocidadLateral * Time.deltaTime, Space.World);
        }

        // Girar ruedas
        if (moviendose)
        {
            ruedaTraseraIzquierda.Rotate(velocidadGiroRuedas * Time.deltaTime, 0, 0);
            ruedaTraseraDerecha.Rotate(velocidadGiroRuedas * Time.deltaTime, 0, 0);
            ruedaDelanteraIzquierda.Rotate(velocidadGiroRuedas * Time.deltaTime, 0, 0);
            ruedaDelanteraDerecha.Rotate(velocidadGiroRuedas * Time.deltaTime, 0, 0);
        }

        // Salir
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Penalizador"))
        {
            puntos -= 5;
            ActualizarHUD();
            Debug.Log("Puntos: " + puntos);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Especial"))
        {
            especiales++;
            ActualizarHUD();
            Debug.Log("Especiales: " + especiales);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("GameOver"))
        {
            textoFinal.text = "GAME OVER";
            Destroy(gameObject);
        }

        if (other.CompareTag("Meta"))
        {
            textoFinal.text = "JUEGO TERMINADO\n\nPuntos: " + puntos + "\nEspeciales: " + especiales;

            juegoTerminado = true;
        }
    }

    void ActualizarHUD()
    {
        textoPuntos.text = "Puntos: " + puntos;
        textoEspeciales.text = "Especiales: " + especiales;
    }
}