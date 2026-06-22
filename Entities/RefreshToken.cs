using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiPedidos.Entities
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Token { get; set; } = string.Empty;

        public string? JwtId { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataExpiracao { get; set; }
        public bool Revogado { get; set; }


        //O token é válido se não expirou E não foi revogado
        [NotMapped]
        public bool EstaAtivo => DateTime.UtcNow <= DataExpiracao && !Revogado;

        [Required]
        public string UserId { get; set; } = string.Empty;


        // Propriedade de navegação do Entity Framework para o usuário do Identity
        [ForeignKey(nameof(UserId))]
        public IdentityUser? User { get; set; }
    }
}
