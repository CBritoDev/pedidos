using ApiPedidos.Contracts;
using ApiPedidos.Dtos.Request;
using ApiPedidos.Dtos.Response;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        UserManager<IdentityUser> _userManager,
        RoleManager<IdentityRole> _roleManager,
        IAuthService _authService,
        IConfiguration _configuration)
        : ControllerBase
    {
        [HttpPost("registrar")] 
        public async Task<IActionResult> Registrar([FromBody] CadastroRequest request)
        {
            var novoUsuario = new IdentityUser
            {
                UserName = request.Email,
                Email = request.Email
            };

            var resultado = await _userManager.CreateAsync(novoUsuario, request.Senha);

            if (resultado.Succeeded)
            {
                return StatusCode(201, new { Mensagem = "Usuário criado com sucesso" });
            }

            var erros = resultado.Errors.Select(e => e.Description);

            return BadRequest(new { Mensagem = "Erro ao criar usuário", Erro = erros });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var token = await _authService.Login(request);

            if (token == null)
                return Unauthorized("Email ou Senha incorretos.");

            return Ok(new { Mensagem = "Usuário validado com sucesso", token.Token, token.RefreshToken });
        }

        [HttpPost("dar-permissao-admin")]
        public async Task<IActionResult> DarPermissaoAdmin(string email)
        {
            var usuario = await _userManager.FindByEmailAsync(email);
            if (usuario == null) return NotFound(new { Mensagem = "Usuário não encontrado." });

            
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            await _userManager.AddToRoleAsync(usuario, "Admin");

            return Ok(new { Mensagem = $"Usuário {email} agora é um Admin!" });
        }


        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var response = await _authService.RenovarToken(request);

            if (response == null)
                return Unauthorized(new { Mensagem = "Token inválido ou expirado. Por favor, realize o login novamente." });

            return Ok(response);
        }

        [HttpGet("login-google")]
        public IActionResult LoginGoogle()
        {
            //informamos ao google onde o usuario após o login
            var propriedades = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse") };

            return Challenge(propriedades, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("GoogleResponse")]
        public async Task<IActionResult> GoogleResponse()
        {
            var resultado = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

            if(!resultado.Succeeded)
                return BadRequest(new { Mensagem = "Falha ao autenticar com o Google." });

            var email = resultado.Principal.FindFirstValue(ClaimTypes.Email);

            if(email == null)
                return BadRequest(new { Mensagem = "E-mail não fornecido pelo Google." });

            var usuario = await _userManager.FindByEmailAsync(email);

            if(usuario == null)
            {
                usuario = new IdentityUser { UserName = email, Email = email };
                await _userManager.CreateAsync(usuario);


                //dizemos ao banco de dados que esse usuario loga via google
                var googleId = resultado.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
                await _userManager.AddLoginAsync(usuario, new UserLoginInfo("Google", googleId!, "Google"));
            }

            var tokens = await _authService.GerarTokenUsuario(usuario);

            return Ok(new { Mensagem = "Login com Google realizado com sucesso!", Tokens = tokens });
        }


        public class CadastroRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Senha { get; set; } = string.Empty;
        }
    }
}
