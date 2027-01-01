using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ApplicationDbContext _context;

    public UsersController(ISender sender, ApplicationDbContext context)
    {
        _sender = sender;
        _context = context;
    }

    private async Task<bool> IsCallerGlobalAsync()
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int callerId);
        if (callerId <= 0) return false;

        return await _context.Users.AsNoTracking()
            .Where(u => u.Id == callerId && !u.IsDelete && u.IsActive)
            .Select(u => u.IsGlobal)
            .FirstOrDefaultAsync();
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0)
    {
        bool isGlobalCaller = await IsCallerGlobalAsync();
        var (effBranchId, _) = Request.ResolveScope(branchId);
        int targetBranchId = (isGlobalCaller && branchId == 0) ? 0 : effBranchId;
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(targetBranchId, companyId);
        int effCompanyId = Request.ResolveCompanyId(companyId);

        var result = await _sender.Send(new GetAllUsersQuery(targetBranchId, IncludeGlobal: isGlobalCaller));
        if (!isGlobalCaller)
        {
            result = result.Where(u => !u.IsGlobal && (targetBranchId <= 0 || u.BranchId == targetBranchId)).ToList();
        }
        if (allowedBranchIds != null)
        {
            var set = allowedBranchIds.ToHashSet();
            result = result.Where(u =>
                (isGlobalCaller && u.IsGlobal) ||
                (effCompanyId > 0 && u.CompanyId == effCompanyId) ||
                set.Contains(u.BranchId)).ToList();
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetUserByIdQuery(id));
        if (result == null) return NotFound();

        // Global user accounts are only visible to Global users
        if (result.IsGlobal && !await IsCallerGlobalAsync())
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _sender.Send(new CheckLoginUserQuery(dto.UserName, dto.Password));
        if (result == null || !result.IsLoginAllowed) return Unauthorized(new { message = "Invalid username or password" });
        var options = HttpContext.RequestServices.GetRequiredService<Microsoft.Extensions.Options.IOptionsMonitor<BearerTokenOptions>>().Get("ProductionSession");
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, result.UserId.ToString()) }, "ProductionSession");
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity),
            new AuthenticationProperties { ExpiresUtc = DateTimeOffset.UtcNow.Add(options.BearerTokenExpiration) }, "ProductionSession");
        result.AccessToken = options.BearerTokenProtector.Protect(ticket);
        return Ok(result);
    }

    [HttpPost("change-password")]
    public async Task<ActionResult<Result>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var result = await _sender.Send(new UpdateUserPasswordCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateUserDto dto)
    {
        // Enforce backend check: Only existing Global Admins can create a Global Admin user
        if (dto.IsGlobal && !await IsCallerGlobalAsync())
        {
            return BadRequest(Result<int>.Failure("Only Global Administrators can create Global user accounts."));
        }

        var result = await _sender.Send(new CreateUserCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateUserDto dto)
    {
        bool callerIsGlobal = await IsCallerGlobalAsync();

        if (dto.IsGlobal && !callerIsGlobal)
        {
            return BadRequest(Result.Failure("Only Global Administrators can grant Global Administrator access."));
        }

        // Prevent non-global users from modifying global accounts
        var targetUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == dto.Id && !u.IsDelete);
        if (targetUser != null && targetUser.IsGlobal && !callerIsGlobal)
        {
            return BadRequest(Result.Failure("Only Global Administrators can modify Global user accounts."));
        }

        var result = await _sender.Send(new UpdateUserCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);

        // Prevent deleting global admin unless caller is global admin
        var targetUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && !u.IsDelete);
        if (targetUser != null && targetUser.IsGlobal && !await IsCallerGlobalAsync())
        {
            return BadRequest(Result.Failure("Only Global Administrators can delete Global user accounts."));
        }

        var result = await _sender.Send(new DeleteUserCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
