using MarketMultiTenant.API.Mappers;
using MarketMultiTenant.API.Models.Base;
using MarketMultiTenant.API.Models.Users;
using MarketMultiTenant.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    /// <summary>
    /// Controller para gerenciamento de usuários (multi-tenant)
    /// </summary>
    [Route("api/users")]
    [Authorize(Roles = "Admin,AdminTenant")]
    public class UsersController : BaseApiController
    {
        private readonly IUserManagementService _userManagementService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserManagementService userManagementService, ILogger<UsersController> logger)
        {
            _userManagementService = userManagementService;
            _logger = logger;
        }

        /// <summary>
        /// Lista todos os usuários
        /// Admin: vê todos os usuários de todos os tenants
        /// AdminTenant: vê apenas usuários do seu tenant
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserResponse>), 200)]
        public async Task<IActionResult> GetAllUsers()
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                _logger.LogInformation("Iniciando busca de todos os usuários.");
                var users = await _userManagementService.GetAllUsersAsync(tenantId);
                var response = users.ToApiResponse();
                _logger.LogInformation("Usuários obtidos com sucesso. Total: {Count}", response.Count());
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter usuários.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém um usuário por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                _logger.LogInformation("Buscando usuário por ID: {Id}", id);
                var user = await _userManagementService.GetUserByIdentifierAsync(id, tenantId);

                if (user == null)
                    return NotFound(new { error = "Usuário não encontrado" });

                var response = user.ToApiResponse();
                _logger.LogInformation("Usuário encontrado: {Id}", id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar usuário: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Lista usuários por tenant
        /// </summary>
        [HttpGet("tenant/{tenant}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(IEnumerable<UserResponse>), 200)]
        public async Task<IActionResult> GetUsersByTenant(string tenant)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                _logger.LogInformation("Buscando usuários por tenant: {Tenant}", tenant);
                var users = await _userManagementService.GetUsersByTenantAsync(tenant);
                var response = users.ToApiResponse();
                _logger.LogInformation("Usuários do tenant obtidos: {Tenant} - Total: {Count}", tenant, response.Count());
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar usuários por tenant: {Tenant}", tenant);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Lista usuários paginados
        /// </summary>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedUsersResponse), 200)]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                _logger.LogInformation("Buscando usuários paginados. Página: {PageNumber}, Tamanho: {PageSize}", pageNumber, pageSize);

                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                var (items, totalCount) = await _userManagementService.GetPagedAsync(pageNumber, pageSize, tenantId);
                var response = (items, totalCount).ToApiResponse(pageNumber, pageSize);

                _logger.LogInformation("Usuários paginados obtidos. Página: {PageNumber}, Total: {TotalCount}", pageNumber, totalCount);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar usuários paginados.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Cria um novo usuário em um tenant
        /// Se o email já existe, adiciona o usuário ao tenant especificado com nova senha
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(UserResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                _logger.LogInformation("Criando usuário: {Email} para tenant: {Tenant}", request.Email, request.TenantIdentifier);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var dto = request.ToDto();
                var user = await _userManagementService.CreateUserAsync(dto, tenantId);

                if (user == null)
                {
                    _logger.LogWarning("Falha ao criar usuário: {Email}", request.Email);
                    return BadRequest(new { error = "Não foi possível criar o usuário. Verifique os dados e tente novamente." });
                }

                var response = user.ToApiResponse();
                _logger.LogInformation("Usuário criado com sucesso: {Email} - ID: {Id}", request.Email, user.Id);
                return CreatedAtAction(nameof(GetUserById), new { id = user.Identifier }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao criar usuário: {Email}", request.Email);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Atualiza um usuário existente
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UserResponse), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                var userClaim = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");

                var userValidate = await _userManagementService.GetUserByIdentifierAsync(id, tenantId);

                if (userClaim?.Value == userValidate!.Email)
                    return NotFound(new { error = "Usuário não encontrado" });

                _logger.LogInformation("Atualizando usuário ID: {Id}", id);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var dto = request.ToDto();
                var user = await _userManagementService.UpdateUserAsync(id, dto, tenantId);

                if (user == null)
                {
                    _logger.LogWarning("Usuário não encontrado para atualização: {Id}", id);
                    return NotFound(new { error = "Usuário não encontrado" });
                }

                var response = user.ToApiResponse();
                _logger.LogInformation("Usuário atualizado com sucesso: {Id}", id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao atualizar usuário: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Deleta um usuário (remove de todos os tenants)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                var userClaim = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");

                var user = await _userManagementService.GetUserByIdentifierAsync(id, tenantId);

                if (userClaim?.Value == user!.Email)
                    return NotFound(new { error = "Usuário não encontrado" });

                _logger.LogInformation("Deletando usuário ID: {Id}", id);

                var result = await _userManagementService.DeleteUserAsync(id, tenantId);

                if (!result)
                {
                    _logger.LogWarning("Usuário não encontrado para deletar: {Id}", id);
                    return NotFound(new { error = "Usuário não encontrado" });
                }

                _logger.LogInformation("Usuário deletado com sucesso: {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao deletar usuário: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Ativa um usuário (ativa em todos os tenants)
        /// </summary>
        [HttpPut("{id}/activate")]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ActivateUser(Guid id)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                var userClaim = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");

                var user = await _userManagementService.GetUserByIdentifierAsync(id, tenantId);

                if (userClaim?.Value == user!.Email)
                    return NotFound(new { error = "Usuário não encontrado" });

                _logger.LogInformation("Ativando usuário ID: {Id}", id);

                var result = await _userManagementService.ActivateUserAsync(id, tenantId);

                if (!result)
                {
                    _logger.LogWarning("Usuário não encontrado para ativar: {Id}", id);
                    return NotFound(new { error = "Usuário não encontrado" });
                }

                _logger.LogInformation("Usuário ativado com sucesso: {Id}", id);
                return Ok(new MessageResponse { Message = "Usuário ativado com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao ativar usuário: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Desativa um usuário (desativa em todos os tenants)
        /// </summary>
        [HttpPut("{id}/deactivate")]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeactivateUser(Guid id)
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                var userClaim = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");

                var user = await _userManagementService.GetUserByIdentifierAsync(id, tenantId);

                if (userClaim?.Value == user!.Email)
                    return NotFound(new { error = "Usuário não encontrado" });

                _logger.LogInformation("Desativando usuário ID: {Id}", id);

                var result = await _userManagementService.DeactivateUserAsync(id, tenantId);

                if (!result)
                {
                    _logger.LogWarning("Usuário não encontrado para desativar: {Id}", id);
                    return NotFound(new { error = "Usuário não encontrado" });
                }

                _logger.LogInformation("Usuário desativado com sucesso: {Id}", id);
                return Ok(new MessageResponse { Message = "Usuário desativado com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao desativar usuário: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Atribui uma role a um usuário (em todos os tenants)
        /// </summary>
        [HttpPost("{userId}/roles")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AssignRole(Guid userId, [FromBody] AssignRoleRequest request)
        {
            try
            {
                _logger.LogInformation("Atribuindo role {Role} ao usuário {UserId}", request.RoleName, userId);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var dto = new Application.DTOs.Auth.AssignRoleRequestDto
                {
                    UserId = userId,
                    RoleName = request.RoleName
                };
                var result = await _userManagementService.AssignRoleToUserAsync(dto);

                if (!result)
                {
                    _logger.LogWarning("Falha ao atribuir role {Role} ao usuário {UserId}", request.RoleName, userId);
                    return BadRequest(new { error = "Não foi possível atribuir a role ao usuário" });
                }

                _logger.LogInformation("Role atribuída com sucesso: {Role} ao usuário {UserId}", request.RoleName, userId);
                return Ok(new MessageResponse { Message = "Role atribuída com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao atribuir role ao usuário {UserId}", userId);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Remove uma role de um usuário (em todos os tenants)
        /// </summary>
        [HttpDelete("{userId}/roles/{roleName}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RemoveRole(long userId, string roleName)
        {
            try
            {
                _logger.LogInformation("Removendo role {Role} do usuário {UserId}", roleName, userId);

                var dto = new Application.DTOs.Auth.RemoveRoleRequestDto
                {
                    UserId = userId,
                    RoleName = roleName
                };

                var result = await _userManagementService.RemoveRoleFromUserAsync(dto);

                if (!result)
                {
                    _logger.LogWarning("Falha ao remover role {Role} do usuário {UserId}", roleName, userId);
                    return BadRequest(new { error = "Não foi possível remover a role do usuário" });
                }

                _logger.LogInformation("Role removida com sucesso: {Role} do usuário {UserId}", roleName, userId);
                return Ok(new MessageResponse { Message = "Role removida com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao remover role do usuário {UserId}", userId);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Lista todas as roles disponíveis
        /// </summary>
        [HttpGet("roles")]
        [ProducesResponseType(typeof(IEnumerable<string>), 200)]
        public async Task<IActionResult> GetAllRoles()
        {
            var tenantId = User.FindFirst("tenantId")?.Value;

            try
            {
                _logger.LogInformation("Obtendo todas as roles.");
                var roles = await _userManagementService.GetAllRolesAsync();
                _logger.LogInformation("Roles obtidas com sucesso. Total: {Count}", roles.Count());
                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter roles.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Cria uma nova role
        /// </summary>
        [HttpPost("roles")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(IEnumerable<string>), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
        {
            try
            {
                _logger.LogInformation("Criando nova role: {RoleName}", request.RoleName);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _userManagementService.CreateRoleAsync(request.RoleName, request.Description);

                if (!result)
                {
                    _logger.LogWarning("Falha ao criar role: {RoleName}", request.RoleName);
                    return BadRequest(new { error = "Role já existe ou não pôde ser criada" });
                }

                _logger.LogInformation("Role criada com sucesso: {RoleName}", request.RoleName);
                return CreatedAtAction(nameof(GetAllRoles), new { Message = "Role criada com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao criar role: {RoleName}", request.RoleName);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }
    }
}
