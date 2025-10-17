using UnityEngine;
using TMPro;

public class MailUI : MonoBehaviour
{
    [Header("Campos de texto")]
    public TMP_InputField campoMensaje;
    public TMP_InputField campoCorreo;
    public TMP_InputField campoCifrado;
    public TextMeshProUGUI textoEstado;
    public TextMeshProUGUI textoDescifrado;

    [Header("Referencias")]
    public EmailSender correo;


    public void AlClic_Enviar()
    {
        if (correo == null)
        {
            MostrarEstado("Falta el componente EmailSender.");
            return;
        }

        string mensaje = campoMensaje ? campoMensaje.text : "";
        string destino = campoCorreo ? campoCorreo.text.Trim() : "";

        if (string.IsNullOrWhiteSpace(mensaje) || string.IsNullOrWhiteSpace(destino))
        {
            MostrarEstado("Completa el mensaje y el correo destino.");
            return;
        }

        string cifrado = CryptoService.Encrypt(mensaje);

        bool enviado = correo.EnviarCorreo(destino, cifrado, "Mensaje cifrado Unity");
        MostrarEstado(enviado ? "Mensaje enviado" : "Error al enviar");
    }

    public void AlClic_Descifrar()
    {
        string cifrado = campoCifrado ? campoCifrado.text : "";

        if (string.IsNullOrWhiteSpace(cifrado))
        {
            MostrarEstado("Pega el texto cifrado, para pruebas");
            return;
        }

        try
        {
            string plano = CryptoServiceDecrypt.Decrypt(cifrado);
            if (textoDescifrado) textoDescifrado.text = plano;
            MostrarEstado("Se ha decifrado el mensaje");
            GUIUtility.systemCopyBuffer = plano;
        }
        catch
        {
            MostrarEstado("No se pudo descifrar el mensaje.");
            if (textoDescifrado) textoDescifrado.text = "";
        }
    }

    void MostrarEstado(string texto)
    {
        if (textoEstado) textoEstado.text = texto;
        Debug.Log(texto);
    }
}
