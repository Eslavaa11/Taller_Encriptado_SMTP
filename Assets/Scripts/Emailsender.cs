using System.Net;
using System.Net.Mail;
using UnityEngine;

public class EmailSender : MonoBehaviour
{
    [Header("Datos del correo")]
    public string correoRemitente = "tucorreo@gmail.com";
    public string claveCorreo = "clave_de_aplicacion";

    [Header("Servidor SMTP")]
    public string servidor = "smtp.gmail.com";
    public int puerto = 587;

    [Header("Asunto por defecto")]
    public string asunto = "Mensaje cifrado Unity";


    public bool EnviarCorreo(string destino, string cuerpo, string asuntoExtra = null)
    {
        string asuntoFinal = string.IsNullOrEmpty(asuntoExtra) ? asunto : asuntoExtra;

        MailMessage mensaje = new MailMessage();
        mensaje.From = new MailAddress(correoRemitente);
        mensaje.To.Add(destino);
        mensaje.Subject = asuntoFinal;
        mensaje.Body = cuerpo;

        SmtpClient smtp = new SmtpClient(servidor)
        {
            Port = puerto,
            EnableSsl = true,
            Credentials = new NetworkCredential(correoRemitente, claveCorreo)
        };

        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        try
        {
            smtp.Send(mensaje);
            Debug.Log("Correo enviado correctamente.");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error al enviar: " + e.Message);
            return false;
        }
    }
}
