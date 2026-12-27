using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivarCubosEsferas : MonoBehaviour
{
    [SerializeField] private List<GameObject> activarCosas;
    [SerializeField] private List<GameObject> desactivarCosas;

    private void Start()
    {
        ActivarModo();
    }

    public void ActivarModo()
    {
        foreach (GameObject obj in activarCosas)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        foreach (GameObject obj in desactivarCosas)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }
}

