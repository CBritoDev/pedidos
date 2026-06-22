using Microsoft.AspNetCore.Identity;

namespace ApiPedidos.Extensions
{
    public class IdentityMensagensPortugues : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
        {
            return new IdentityError
            {
                Code = nameof(PasswordTooShort),
                Description = $"A senha deve ter no mínimo {length} caracteres."
            };
        }

        // Sobrescrevemos o erro de falta de caractere especial
        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresNonAlphanumeric),
                Description = "A senha deve conter pelo menos um caractere especial (ex: @, #, $, %)."
            };
        }

        // Sobrescrevemos o erro de falta de letra minúscula
        public override IdentityError PasswordRequiresLower()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresLower),
                Description = "A senha deve conter pelo menos uma letra minúscula ('a'-'z')."
            };
        }

        // Sobrescrevemos o erro de falta de letra maiúscula
        public override IdentityError PasswordRequiresUpper()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresUpper),
                Description = "A senha deve conter pelo menos uma letra maiúscula ('A'-'Z')."
            };
        }

        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError
            {
                Code = nameof(DuplicateUserName),
                Description = "O nome de usuário fornecido já está em uso."
            };
        }
    }
}
