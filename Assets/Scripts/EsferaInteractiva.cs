using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EsferaInteractiva : MonoBehaviour
{
    public Light luz;
    public AudioSource audioSource;
    private bool activa = false;
    [SerializeField] ReflejosManager manager;

    public void Activar(bool sonido)
    {
        activa = true;
        if (luz != null)
        {
            luz.enabled = true;
            luz.color = Color.white;
        }

        if (audioSource != null && sonido)
            audioSource.Play();

        
        if (manager != null)
            manager.VibrarPorPosicion(transform.position.x); //Pasa la posición en X
    }


    public void Desactivar(bool fueGolpeada)
    {
        activa = false;

        if (luz != null)
        {
            luz.color = fueGolpeada ? Color.green : Color.red;
            Invoke(nameof(ApagarLuz), 0.5f);
        }

        if (audioSource != null)
            audioSource.Stop();

        if (!fueGolpeada)
            manager.RegistrarFallo();
    }

    private void ApagarLuz()
    {
        if (luz != null)
            luz.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!activa) return;

        if (other.CompareTag("Mano"))
        {
            manager.RegistrarAcierto();
            Desactivar(true);
        }
    }

    public bool EstaActiva()
    {
        return activa;
    }
}

