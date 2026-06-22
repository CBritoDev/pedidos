using ApiPedidos.Contracts;
using ApiPedidos.Dtos.Request;
using ApiPedidos.Dtos.Response;
using ApiPedidos.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ApiPedidos.Services
{
    public class AuthService(
        UserManager<IdentityUser> _userManager,
        IConfiguration _configuration,
        IRefreshTokenRepository _refreshTokenRepository
        ) : IAuthService
    {
        
        public async Task<LoginResponse?> Login(LoginRequest request)
        {
            var usuario = await _userManager.FindByEmailAsync(request.Email);
            if (usuario == null || !await _userManager.CheckPasswordAsync(usuario, request.Password))
                return null;

            var jwtToken =  await GerarToken(usuario);

            if (string.IsNullOrEmpty(jwtToken))
                return null;

            var refreshToken = GerarRefreshToken(usuario.Id);

            await _refreshTokenRepository.AdicionarAsync(refreshToken);

            return new LoginResponse
            {
                Token = jwtToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<string?> GerarToken(IdentityUser user)
        {
            var segredo = _configuration["JwtSettings:Secret"];
            var expiracao = int.Parse(_configuration["JwtSettings:ExpiracaoHoras"]!);

            var chave = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(segredo!));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256Signature);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.Id),
                new Claim(JwtRegisteredClaimNames.Email,user.Email!),
            };

            var roles = await _userManager.GetRolesAsync(user);

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(expiracao),
                SigningCredentials = credenciais
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        private RefreshToken GerarRefreshToken(string userId)
        {
            var randomNumber = new byte[64];

            using(var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            };

            var refreshToken = new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                DataExpiracao = DateTime.UtcNow.AddDays(7),
                DataCriacao = DateTime.UtcNow,
                UserId = userId,
                Revogado = false
            };

            return refreshToken;
        }

        public async Task<LoginResponse?> RenovarToken(RefreshTokenRequest tokenRequest)
        {
            var refresh = await _refreshTokenRepository.ObterPorTokenAsync(tokenRequest.RefreshToken);

            if (refresh == null || !refresh.EstaAtivo)
                return null;

            var usuario = await _userManager.FindByIdAsync(refresh.UserId);

            if (usuario == null)
                return null;

            refresh.Revogado = true;

            await _refreshTokenRepository.AtualizarAsync(refresh);

            var token = await GerarToken(usuario);

            var refreshToken = GerarRefreshToken(usuario.Id);

            await _refreshTokenRepository.AdicionarAsync(refreshToken);

            return new LoginResponse
            {
                RefreshToken = refreshToken.Token,
                Token = token!
            };
        }

        public async Task<LoginResponse> GerarTokenUsuario(IdentityUser usuario)
        {
            var jwtToken = await GerarToken(usuario);
            var refreshToken = GerarRefreshToken(usuario.Id);

            await _refreshTokenRepository.AdicionarAsync(refreshToken);

            return new LoginResponse
            {
                Token = jwtToken!,
                RefreshToken = refreshToken.Token
            };
        }
    }
}
