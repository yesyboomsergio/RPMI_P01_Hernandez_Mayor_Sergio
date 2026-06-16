//Librerías que se usan en el script
using UnityEngine;

public class CarControl : MonoBehaviour
{ //La llave inicial significa el inicio de la clase CarControl

    //Función se ejecuta en el primer frame en el que el script está activo
    //Esta función solo se ejecuta una vez
    void Start()
    { //Inicio de la función

        print("Hola");


    } //Fin de la función

    // Update is called once per frame



    //Función que se ejecutará en todos los frames en el que el script esté activo
    void Update()
    {
        //print("Adiós");
        transform.Translate(0, 0, 0.01f, Space.World);

    }
}
