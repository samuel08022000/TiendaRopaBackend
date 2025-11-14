using System.Net;
using System.Net.Mail;
using TiendaRopaBackend.Models;

namespace TiendaRopaBackend.Services
{
    public class EmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;
        private readonly string _senderName;

        public EmailService(IConfiguration configuration)
        {
            _smtpServer = configuration["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
            _smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"] ?? "587");
            _senderEmail = configuration["EmailSettings:SenderEmail"] ?? "shvf2006@gmail.com";
            _senderPassword = configuration["EmailSettings:SenderPassword"] ?? "tu_contraseña_app";
            _senderName = configuration["EmailSettings:SenderName"] ?? "Tienda de Ropa";
        }

        public async Task<bool> EnviarOTP(string emailDestino, string otp, string nombreUsuario)
        {
            try
            {
                var mensaje = new MailMessage();
                mensaje.From = new MailAddress(_senderEmail, _senderName);
                mensaje.To.Add(emailDestino);
                mensaje.Subject = "🔐 Código de Verificación - Tienda de Ropa";

                mensaje.Body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ 
            font-family: 'Arial', sans-serif; 
            background-color: #f4f4f4;
            margin: 0;
            padding: 20px;
        }}
        .container {{
            max-width: 600px;
            margin: 0 auto;
            background: white;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow: hidden;
        }}
        .header {{
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 30px;
            text-align: center;
        }}
        .content {{
            padding: 30px;
        }}
        .otp-code {{
            font-size: 42px;
            font-weight: bold;
            text-align: center;
            color: #667eea;
            margin: 30px 0;
            padding: 20px;
            background-color: #f8f9ff;
            border: 2px dashed #667eea;
            border-radius: 10px;
            letter-spacing: 8px;
        }}
        .info-box {{
            background: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin: 20px 0;
            border-left: 4px solid #667eea;
        }}
        .footer {{
            text-align: center;
            margin-top: 30px;
            font-size: 12px;
            color: #666;
            padding: 20px;
            background: #f8f9fa;
        }}
        .warning {{
            color: #e74c3c;
            font-weight: bold;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🛍️ Tienda de Ropa</h1>
            <p>Tu código de verificación</p>
        </div>
        <div class='content'>
            <h2>Hola {nombreUsuario},</h2>
            <p>Has solicitado un código de verificación para tu cuenta.</p>
            
            <div class='otp-code'>{otp}</div>
            
            <div class='info-box'>
                <p><strong>📧 Email:</strong> {emailDestino}</p>
                <p><strong>⏰ Hora de solicitud:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                <p><strong>⌛ Válido por:</strong> 10 minutos</p>
            </div>
            
            <p class='warning'>⚠️ Si no solicitaste este código, por favor ignora este mensaje.</p>
            
            <p>Gracias,<br>El equipo de Tienda de Ropa</p>
        </div>
        <div class='footer'>
            <p>&copy; 2024 Tienda de Ropa. Todos los derechos reservados.</p>
            <p>Este es un mensaje automático, por favor no respondas a este correo.</p>
        </div>
    </div>
</body>
</html>";
                mensaje.IsBodyHtml = true;

                using var smtpClient = new SmtpClient(_smtpServer, _smtpPort);
                smtpClient.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                smtpClient.EnableSsl = true;
                smtpClient.Timeout = 30000; // 30 segundos timeout

                Console.WriteLine($"📤 Intentando enviar OTP a: {emailDestino}");
                Console.WriteLine($"🔑 Usando cuenta: {_senderEmail}");

                await smtpClient.SendMailAsync(mensaje);

                Console.WriteLine($"✅ OTP ENVIADO EXITOSAMENTE a: {emailDestino}");
                Console.WriteLine($"🔐 Código: {otp}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR AL ENVIAR EMAIL:");
                Console.WriteLine($"📍 Destinatario: {emailDestino}");
                Console.WriteLine($"📧 Remitente: {_senderEmail}");
                Console.WriteLine($"🔍 Error: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"🔍 Error interno: {ex.InnerException.Message}");
                }

                return false;
            }
        }

        public async Task<bool> EnviarOTPRecuperacion(string emailDestino, string otp, string nombreUsuario)
        {
            try
            {
                var mensaje = new MailMessage();
                mensaje.From = new MailAddress(_senderEmail, _senderName);
                mensaje.To.Add(emailDestino);
                mensaje.Subject = "🔄 Recuperación de Contraseña - Tienda de Ropa";

                mensaje.Body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ 
            font-family: 'Arial', sans-serif; 
            background-color: #f4f4f4;
            margin: 0;
            padding: 20px;
        }}
        .container {{
            max-width: 600px;
            margin: 0 auto;
            background: white;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow: hidden;
        }}
        .header {{
            background: linear-gradient(135deg, #ff6b6b 0%, #ee5a24 100%);
            color: white;
            padding: 30px;
            text-align: center;
        }}
        .content {{
            padding: 30px;
        }}
        .otp-code {{
            font-size: 42px;
            font-weight: bold;
            text-align: center;
            color: #e74c3c;
            margin: 30px 0;
            padding: 20px;
            background-color: #fff5f5;
            border: 2px dashed #e74c3c;
            border-radius: 10px;
            letter-spacing: 8px;
        }}
        .info-box {{
            background: #fff5f5;
            padding: 15px;
            border-radius: 8px;
            margin: 20px 0;
            border-left: 4px solid #e74c3c;
        }}
        .footer {{
            text-align: center;
            margin-top: 30px;
            font-size: 12px;
            color: #666;
            padding: 20px;
            background: #f8f9fa;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔄 Recuperación de Cuenta</h1>
            <p>Tienda de Ropa</p>
        </div>
        <div class='content'>
            <h2>Hola {nombreUsuario},</h2>
            <p>Has solicitado recuperar tu contraseña. Usa el siguiente código para continuar:</p>
            
            <div class='otp-code'>{otp}</div>
            
            <div class='info-box'>
                <p><strong>📧 Email:</strong> {emailDestino}</p>
                <p><strong>⏰ Hora de solicitud:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                <p><strong>⌛ Válido por:</strong> 10 minutos</p>
            </div>
            
            <p class='warning'>⚠️ Si no solicitaste recuperar tu contraseña, por favor ignora este mensaje.</p>
            
            <p>Saludos,<br>El equipo de Tienda de Ropa</p>
        </div>
        <div class='footer'>
            <p>&copy; 2024 Tienda de Ropa. Todos los derechos reservados.</p>
        </div>
    </div>
</body>
</html>";
                mensaje.IsBodyHtml = true;

                using var smtpClient = new SmtpClient(_smtpServer, _smtpPort);
                smtpClient.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                smtpClient.EnableSsl = true;
                smtpClient.Timeout = 30000;

                Console.WriteLine($"📤 Intentando enviar recuperación a: {emailDestino}");

                await smtpClient.SendMailAsync(mensaje);

                Console.WriteLine($"✅ EMAIL DE RECUPERACIÓN ENVIADO a: {emailDestino}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR AL ENVIAR EMAIL DE RECUPERACIÓN:");
                Console.WriteLine($"📍 Destinatario: {emailDestino}");
                Console.WriteLine($"🔍 Error: {ex.Message}");
                return false;
            }
        }
    }
}