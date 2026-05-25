using ABMLiqSueldos.Models;
using ABMLiqSueldos.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ABMLiqSueldos;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly _931Repository _repo;
  
    public AuthController(IConfiguration config, _931Repository _931Repository)
    {
        _config = config;
        _repo = _931Repository;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        // Validación simple temporal
        System.IO.File.AppendAllText(@"C:\Logs\api.txt",
    ">>> HIT LOGIN ENDPOINT\n");

        Usuarios  usuario =await _repo.UsuarioSeleccionar(
        request.Usuario,
        request.Password);

        if (usuario == null)
        {
            //
            
                System.IO.File.AppendAllText(@"C:\Logs\api.txt",
    $"LOGIN USER: {request.Usuario} PASSWORD: {request.Password}{Environment.NewLine}");
            
            return Unauthorized();
        }

        var tokenHandler =
            new JwtSecurityTokenHandler();

        var key = Encoding.UTF8.GetBytes(
            _config["Jwt:Key"]);

        var expireMinutes = Convert.ToInt32(
      _config["Jwt:ExpireMinutes"]);
        var claims = new[]
{
    new Claim(
        ClaimTypes.NameIdentifier,
        usuario.Idusuario.ToString()
    ),

    new Claim(
        ClaimTypes.Name,
        request.Usuario
    )
};


        var tokenDescriptor =
            new SecurityTokenDescriptor
            {
              

Subject = new ClaimsIdentity(claims),


                Expires = DateTime.UtcNow.AddMinutes(expireMinutes),

                Issuer = _config["Jwt:Issuer"],

                Audience = _config["Jwt:Audience"],

                SigningCredentials =
                    new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
            };

        var token =
            tokenHandler.CreateToken(tokenDescriptor);

        return Ok(new
        {
            token =
                tokenHandler.WriteToken(token)
        });
    }
}