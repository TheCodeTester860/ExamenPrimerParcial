using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Niantic.Lightship.AR.Semantics;

public class DetectorEdificios : MonoBehaviour
{
    public ARSemanticSegmentationManager managerDeSegmentacion;
    public GameObject miModelo;
    public UnityEngine.UI.Text textoDePrueba;

    void Update()
    {
        if (managerDeSegmentacion == null || miModelo == null) return;

        int x = Screen.width / 2;
        int y = Screen.height / 2;
        
        var canales = managerDeSegmentacion.GetChannelNamesAt(x, y);

        // CAMBIO 1: Agregué "sky" (cielo) para que sea más fácil de detectar
        if (canales.Contains("building") || canales.Contains("architecture") || canales.Contains("wall") || canales.Contains("sky")) 
        {
            miModelo.SetActive(true);
            
            // CAMBIO 2: Cambié 3.0f por 50.0f. 
            // ¡Si el modelo es escala 50, necesita estar a 50 metros para verse bien!
            miModelo.transform.position = Camera.main.transform.position + (Camera.main.transform.forward * 50.0f);
            
            miModelo.transform.LookAt(Camera.main.transform);
            
            if(textoDePrueba != null) textoDePrueba.text = "¡OBJETIVO DETECTADO!";
        }
        else
        {
            miModelo.SetActive(false);
            if(textoDePrueba != null) textoDePrueba.text = "Buscando...";
        }
    }
}