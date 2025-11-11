using System.ComponentModel.DataAnnotations;

namespace MarketMultiTenant.API.Models.Tenants
{
    public class TenantResponse
    {
        public Guid Id { get; set; }
        public string TenantIdentificador { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string SchemaName { get; set; } = string.Empty;
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }
    }

    public class CriarTenantRequest
    {
        [Required(ErrorMessage = "Identificador é obrigatório")]
        [MinLength(3, ErrorMessage = "Identificador deve ter pelo menos 3 caracteres")]
        [RegularExpression(@"^[a-z0-9-_]+$", ErrorMessage = "Identificador deve conter apenas letras minúsculas, números e hífens")]
        public string Identificador { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
        public string Nome { get; set; } = string.Empty;
    }
}