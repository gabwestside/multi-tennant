using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MarketMultiTenant.API
{
    public class TenantHeaderOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Adicionar header X-Tenant-Id apenas para controllers específicas
            var controllerName = context.ApiDescription.ActionDescriptor.RouteValues["controller"];

            if (controllerName is "Clientes" or "Produtos" or "Pedidos" or "Users")
            {
                operation.Parameters ??= new List<OpenApiParameter>();

                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "X-Tenant-Id",
                    In = ParameterLocation.Header,
                    Description = "Identificador do Tenant (obrigatório para operações multi-tenant)",
                    Required = controllerName is not "Users",
                    Schema = new OpenApiSchema
                    {
                        Type = "string",
                        Example = new Microsoft.OpenApi.Any.OpenApiString(string.Empty)
                    }
                });
            }
        }
    }
}