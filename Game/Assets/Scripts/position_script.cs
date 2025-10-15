using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;

public class position_script : MonoBehaviour, IPosition
{
    // Start is called before the first frame update
    public void SetRandomY(NonRandomGenerator generator)
    {
        // Genera un valore casuale (0 o 3) per la coordinata y
        //var randValue = Random.value;
        var randValue = generator.GetNumber();
        float posY = randValue > 0.5f ? 0.30f : 1.30f;

        // Ottieni la posizione corrente dell'oggetto
        Vector3 posizioneCorrente = transform.position;

        // Assegna la nuova coordinata y mantenendo le altre coordinate invariate
        posizioneCorrente.y += posY;

        // Imposta la nuova posizione dell'oggetto
        transform.position = posizioneCorrente;

        // Stampa la posizione finale per debu
    }

    // Update is called once per frame

}
