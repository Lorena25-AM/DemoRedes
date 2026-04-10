using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UIElements;

public class Red : MonoBehaviour
{
    private Button btnLeer;
    private TextField tfResultado;
    private DropdownField dfOpciones;

    // Estructura para el horóscopo
    public struct Horoscopo
    {
        public string date;
        public string sign;
        public string horoscope;
    }

    public struct Publicacion
    {
        public string body;
        public string title;
        public int userId;
    }

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        btnLeer = root.Q<Button>("BotonLeer");
        tfResultado = root.Q<TextField>("Resultado");
        dfOpciones = root.Q<DropdownField>("Opciones");

        btnLeer.clicked += LeerTextoPlano;
    }

    private void LeerTextoPlano()
    {
        //StartCoroutine(DescargarTextoPlano());
        StartCoroutine(SubirJson());
        tfResultado.value = "Descargando datos...";
        
    }

    //Corrutina, se ejecuta de manera concurrente("paralelo")
    private IEnumerator DescargarTextoPlano()
    {
        string signo = dfOpciones.choices[dfOpciones.index];
        UnityWebRequest request = UnityWebRequest.Get("https://api.api-ninjas.com/v1/horoscope?zodiac=" + signo);
        yield return request.SendWebRequest(); // Inicia la descarga ASÍNCRONA

        //DESPUES DE CIERTO TIEMPO, continua...
        if (request.result == UnityWebRequest.Result.Success)
        {
            string textoPlano = request.downloadHandler.text;
            tfResultado.value = textoPlano;
            // CONVERTIR a JSON
            Horoscopo h = JsonUtility.FromJson<Horoscopo>(textoPlano);
            tfResultado.value = "FECHA: " + h.date + "\n\n"
                    + "SIGNO: " + h.sign + "\n\n"
                    + "HORÓSCOPO: " + h.horoscope;
        }
        else
        {
            tfResultado.value = "Error al descargar los datos" + request.error;
        }
        request.Dispose();
    }


        private IEnumerator SubirJson()
    {
        Publicacion p = new Publicacion
        {
            title = "Hola Mundo",
            body = "Texto de la publicación...",
            userId = 6
        };

        string datosJson = JsonUtility.ToJson(p);

        UnityWebRequest request = UnityWebRequest.Post("https://jsonplaceholder.typicode.com/posts", 
                                        datosJson, "application/json");
        yield return request.SendWebRequest(); // Inicia la descarga ASÍNCRONA

        //DESPUES DE CIERTO TIEMPO, continua...
        if (request.result == UnityWebRequest.Result.Success)
        {
            string textoPlano = request.downloadHandler.text;
            tfResultado.value = textoPlano;
            // CONVERTIR a JSON
            Horoscopo h = JsonUtility.FromJson<Horoscopo>(textoPlano);
            tfResultado.value = "FECHA: " + h.date + "\n\n"
                    + "SIGNO: " + h.sign + "\n\n"
                    + "HORÓSCOPO: " + h.horoscope;
        }
        else
        {
            tfResultado.value = "Error al descargar los datos" + request.error;
        }
        request.Dispose();
    }
}


