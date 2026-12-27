using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivadorAleatorio : MonoBehaviour
{
    [SerializeField] private float intervalo = 3f;
    private float timer;
    private bool usarSonido = true;
    private EsferaInteractiva[] esferas;

    private bool juegoIniciado = false;

    void Start()
    {
        esferas = GetComponentsInChildren<EsferaInteractiva>();
        timer = intervalo;
    }

    void Update()
    {
        if (!juegoIniciado) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ActivarEsferaAleatoria(HaySonido());
            timer = intervalo;
        }
    }

    public void Iniciar()
    {
        juegoIniciado = true;
    }

    public void EstablecerIntervalo(float nuevoIntervalo)
    {
        this.intervalo = nuevoIntervalo;
    }

    private void ActivarEsferaAleatoria(bool sonido)
    {
        int index = Random.Range(0, esferas.Length);
        EsferaInteractiva esfera = esferas[index];
        esfera.Activar(sonido);

        // Desactiva sola si no se toca a tiempo
        Invoke(nameof(DesactivarTodasNoGolpeadas), intervalo / 3f);
    }

    private void DesactivarTodasNoGolpeadas()
    {
        foreach (EsferaInteractiva esfera in esferas)
        {
            if (esfera.EstaActiva())
                esfera.Desactivar(false); //Fallo
        }
    }

    public void Parar()
    {
        juegoIniciado = false;
        CancelInvoke(); //Asegurar que no queda nada pendiente
    }

    public void SetSonido(bool sonido)
    {
        usarSonido = sonido;
    }

    public bool HaySonido()
    {
        return usarSonido;
    }
}
