using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LOg : MonoBehaviour
{
    private Button btnLogin;
    private TextField tfUsuario;
    private TextField tfContrasena;

    [System.Serializable]
    public struct LoginRequest
    {
        public string usuario;
        public string password;
    }

    [System.Serializable]
    public struct LoginResponse
    {
        public bool success;
        public string mensaje;
        public int idUsuario;
        public int idSesion;
    }

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        btnLogin = root.Q<Button>("Button");
        tfUsuario = root.Q<TextField>("Usuario");
        tfContrasena = root.Q<TextField>("Contrasena");

        if (btnLogin != null)
        {
            btnLogin.clicked += IniciarSesion;
        }
        else
        {
            Debug.LogError("No se encontró el botón 'Button' en la interfaz.");
        }
    }

    private void IniciarSesion()
    {
        Debug.Log("Intentando iniciar sesión...");
        StartCoroutine(EnviarLogin());
    }

    private IEnumerator EnviarLogin()
    {
        LoginRequest datos = new LoginRequest
        {
            usuario = tfUsuario.value,
            password = tfContrasena.value
        };

        string json = JsonUtility.ToJson(datos);

        UnityWebRequest request = new UnityWebRequest("http://localhost:3000/login", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.timeout = 5;

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string respuesta = request.downloadHandler.text;
            Debug.Log("Respuesta del servidor: " + respuesta);

            LoginResponse res = JsonUtility.FromJson<LoginResponse>(respuesta);

            if (res.success)
            {
                Debug.Log("Login correcto");

                SessionData.idUsuario = res.idUsuario;
                SessionData.idSesion = res.idSesion;

                SceneManager.LoadScene("Principal");
            }
            else
            {
                Debug.LogError("Error de login: " + res.mensaje);
            }
        }
        else
        {
            Debug.LogError("Error de conexión: " + request.error);
        }

        request.Dispose();
    }

    void OnDisable()
    {
        if (btnLogin != null)
        {
            btnLogin.clicked -= IniciarSesion;
        }
    }
}
