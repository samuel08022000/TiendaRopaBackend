using Microsoft.AspNetCore.Mvc;
using TiendaRopaBackend.Data;
using TiendaRopaBackend.Models;
using TiendaRopaBackend.Services;

namespace TiendaRopaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly OTPService _otpService;
        private readonly HistorialService _historialService;
        private readonly EmailService _emailService;

        public AuthController(UsuarioRepository usuarioRepository, OTPService otpService,
                            HistorialService historialService, EmailService emailService)
        {
            _usuarioRepository = usuarioRepository;
            _otpService = otpService;
            _historialService = historialService;
            _emailService = emailService;
        }

        // ==================== OPCIÓN 1: LOGIN NORMAL ====================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var usuario = await _usuarioRepository.ValidarCredenciales(request.Email, request.Contraseña);

                if (usuario == null)
                    return Unauthorized(new { Mensaje = "Credenciales incorrectas" });

                await _historialService.RegistrarSesion(usuario.Id, "Login");

                return Ok(new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Email,
                    usuario.Rol,
                    Mensaje = "Login exitoso"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        // ==================== OPCIÓN 2: LOGIN CON VERIFICACIÓN OTP ====================
        [HttpPost("login-con-verificacion")]
        public async Task<IActionResult> LoginConVerificacion([FromBody] LoginRequest request)
        {
            try
            {
                // Primero validar credenciales normales
                var usuario = await _usuarioRepository.ValidarCredenciales(request.Email, request.Contraseña);

                if (usuario == null)
                    return Unauthorized(new { Mensaje = "Credenciales incorrectas" });

                // Generar y enviar OTP
                var otp = _otpService.GenerarOTP();
                var resultado = await _otpService.GuardarOTP(request.Email, otp);

                if (!resultado)
                    return BadRequest(new { Mensaje = "Error al generar código de verificación" });

                // Enviar OTP por email
                var emailEnviado = await _emailService.EnviarOTP(request.Email, otp, usuario.Nombre);

                if (!emailEnviado)
                {
                    return BadRequest(new
                    {
                        Mensaje = "Error al enviar el código de verificación. Por favor intenta nuevamente.",
                        OTP = otp // Solo para desarrollo en caso de error
                    });
                }

                return Ok(new
                {
                    UsuarioId = usuario.Id,
                    Email = usuario.Email,
                    Nombre = usuario.Nombre,
                    RequiereVerificacion = true,
                    Mensaje = "Credenciales correctas. Se ha enviado un código de verificación a tu email."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpPost("verificar-login")]
        public async Task<IActionResult> VerificarLogin([FromBody] VerificarLoginRequest request)
        {
            try
            {
                // Verificar el OTP
                var otpValido = await _otpService.ValidarOTP(request.Email, request.OTPCode);

                if (!otpValido)
                    return BadRequest(new { Mensaje = "Código de verificación inválido o expirado" });

                // Obtener información del usuario
                var usuario = await _usuarioRepository.ObtenerUsuarioPorEmail(request.Email);

                if (usuario == null)
                    return BadRequest(new { Mensaje = "Usuario no encontrado" });

                // Registrar sesión
                await _historialService.RegistrarSesion(usuario.Id, "Login");

                return Ok(new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Email,
                    usuario.Rol,
                    Mensaje = "Verificación exitosa. Login completado."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        // ==================== OPCIÓN 1: RECUPERACIÓN DE CONTRASEÑA ====================
        [HttpPost("solicitar-recuperacion")]
        public async Task<IActionResult> SolicitarRecuperacion([FromBody] SolicitarOTPRequest request)
        {
            try
            {
                // Verificar que el email existe
                var usuario = await _usuarioRepository.ObtenerUsuarioPorEmail(request.Email);
                if (usuario == null)
                    return BadRequest(new { Mensaje = "El email no está registrado" });

                var otp = _otpService.GenerarOTP();
                var resultado = await _otpService.GuardarOTP(request.Email, otp);

                if (!resultado)
                    return BadRequest(new { Mensaje = "Error al generar código de recuperación" });

                // Enviar OTP por email
                var emailEnviado = await _emailService.EnviarOTPRecuperacion(request.Email, otp, usuario.Nombre);

                if (!emailEnviado)
                {
                    return BadRequest(new
                    {
                        Mensaje = "Error al enviar el código de recuperación. Por favor intenta nuevamente.",
                        OTP = otp, // Solo para desarrollo en caso de error
                        Expiracion = "10 minutos"
                    });
                }

                return Ok(new
                {
                    Mensaje = "Código de recuperación enviado a tu correo electrónico",
                    Expiracion = "10 minutos"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpPost("resetear-contraseña")]
        public async Task<IActionResult> ResetearContraseña([FromBody] OTPRequest request)
        {
            try
            {
                var otpValido = await _otpService.ValidarOTP(request.Email, request.OTPCode);

                if (!otpValido)
                    return BadRequest(new { Mensaje = "Código de recuperación inválido o expirado" });

                var resultado = await _otpService.ActualizarContraseña(request.Email, request.NuevaContraseña);

                if (!resultado)
                    return BadRequest(new { Mensaje = "Error al actualizar contraseña" });

                return Ok(new { Mensaje = "Contraseña actualizada exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        // ==================== MÉTODOS COMUNES ====================
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] int usuarioId)
        {
            try
            {
                await _historialService.RegistrarSesion(usuarioId, "Logout");
                return Ok(new { Mensaje = "Logout exitoso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] Usuario usuario)
        {
            try
            {
                // Validar que el email no exista
                if (await _usuarioRepository.ExisteEmail(usuario.Email))
                    return BadRequest(new { Mensaje = "El email ya está registrado" });

                var resultado = await _usuarioRepository.RegistrarUsuario(usuario);

                if (!resultado)
                    return BadRequest(new { Mensaje = "Error al registrar usuario" });

                return Ok(new { Mensaje = "Usuario registrado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        // ==================== MÉTODO EXTRA: VERIFICAR CONFIGURACIÓN EMAIL ====================
        [HttpPost("verificar-configuracion-email")]
        public async Task<IActionResult> VerificarConfiguracionEmail()
        {
            try
            {
                // Enviar email de prueba
                var emailEnviado = await _emailService.EnviarOTP("shvf2006@gmail.com", "123456", "Usuario Prueba");

                if (emailEnviado)
                {
                    return Ok(new
                    {
                        Mensaje = "✅ Configuración de email CORRECTA",
                        Detalles = "El servicio de email está funcionando correctamente"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Mensaje = "❌ Configuración de email INCORRECTA",
                        Detalles = "Revisa la configuración de GSMTP en appsettings.json"
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Mensaje = "❌ Error en configuración de email",
                    Error = ex.Message,
                    Solucion = "Verifica: 1) Contraseña de aplicación, 2) Verificación 2 pasos, 3) Configuración SMTP"
                });
            }
        }
    }
}