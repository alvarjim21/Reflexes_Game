using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPScript : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private Vector3 destino = new Vector3(1f, 1f, 1f);

    public void TP()
    {
        jugador.position = destino;        
    }
}
