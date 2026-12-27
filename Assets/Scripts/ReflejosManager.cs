using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public class ReflejosManager : MonoBehaviour
{   
    //Logica del juego
    [SerializeField] private int rondasTotales;
    [SerializeField] private Transform jugador;
    [SerializeField] private Vector3 salaFinal;
    [SerializeField] private Vector3 salaInicial;
    
    [SerializeField] private ActivadorAleatorio activador;
    [SerializeField] private AudioSource sonidoFinal;
    [SerializeField] private AudioSource musicaMenu;
    
    //Vibracion mandos
    [SerializeField] private XRBaseController controladorIzquierdo;
    [SerializeField] private XRBaseController controladorDerecho;
    [SerializeField] private float intensidad = 1f;
    [SerializeField] private float duracion;

    //Puntuacion
    [SerializeField] private TextMeshPro textoPuntuacion;


    private int puntuacion = 0;
    private int rondasActuales = 0;
    private bool juegoActivo = false;

    public void IniciarJuego()
    {
        puntuacion = 0;
        rondasActuales = 0;
        juegoActivo = true;

        // Parar música del menú si sigue sonando
        if (MusicaMenu.instance != null)
            MusicaMenu.instance.PararMusica();

        Debug.Log("Rondas totales: " + rondasTotales);

        jugador.position = salaInicial;

        if (activador != null)
            activador.Iniciar();
    }


    public void RegistrarAcierto()
    {
        if (!juegoActivo) return;

        puntuacion += 100;
        rondasActuales++;
        Debug.Log("Rondas actuales: " + rondasActuales);
        ComprobarFinJuego();
    }

    public void RegistrarFallo()
    {
        if (!juegoActivo) return;

        puntuacion -= 50;
        rondasActuales++;
        Debug.Log("Rondas actuales: " + rondasActuales);
        ComprobarFinJuego();
    }

    private void ComprobarFinJuego()
    {
        if (rondasActuales >= rondasTotales)
        {
            juegoActivo = false;

            if (activador != null)
                activador.Parar();

            if (sonidoFinal != null)
            {
                sonidoFinal.Play();
                Invoke(nameof(TeletransportarAFinal), sonidoFinal.clip.length);
            }
            else
            {
                TeletransportarAFinal(); 
            }
        }
    }

    private void TeletransportarAFinal()
    {
        jugador.position = salaFinal;
        textoPuntuacion.text = GetPuntuacion().ToString();
        musicaMenu.Play();
    }


    public int GetPuntuacion()
    {
        return puntuacion;
    }

    public bool EstaActivo()
    {
        return juegoActivo;
    }

    public void VibrarPorPosicion(float posX)
    {
        if (posX < -14f) //Izquierda
        {
            controladorIzquierdo?.SendHapticImpulse(intensidad, duracion);
        }
        else if (posX > -13f) //Derecha
        {
            controladorDerecho?.SendHapticImpulse(intensidad, duracion);
        }
        else //Centro
        {
            controladorIzquierdo?.SendHapticImpulse(intensidad, duracion);
            controladorDerecho?.SendHapticImpulse(intensidad, duracion);
        }
    }

    public void SetVibracion(float dur) //Sirve también para poner duración = 0, es decir, no hay vibración
    { 
        duracion = dur;
    }
}