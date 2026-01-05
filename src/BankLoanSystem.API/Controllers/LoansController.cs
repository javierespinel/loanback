using System.Security.Claims;
using BankLoanSystem.Application.DTOs;
using BankLoanSystem.Application.Interfaces;
using BankLoanSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankLoanSystem.API.Controllers;

/// <summary>
/// Controlador para gestión de préstamos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;
    private readonly ILogger<LoansController> _logger;

    public LoansController(ILoanService loanService, ILogger<LoansController> logger)
    {
        _loanService = loanService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<LoanResponseDto>>> GetAllLoans()
    {
        try
        {
            var loans = await _loanService.GetAllLoansAsync();
            return Ok(loans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all loans");
            return StatusCode(500, new { message = "Error al obtener los préstamos" });
        }
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<LoanResponseDto>>> GetPendingLoans()
    {
        try
        {
            var loans = await _loanService.GetPendingLoansAsync();
            return Ok(loans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending loans");
            return StatusCode(500, new { message = "Error al obtener préstamos pendientes" });
        }
    }

    /// <summary>
    /// Obtiene los préstamos del usuario autenticado
    /// </summary>
    [HttpGet("my-loans")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<LoanResponseDto>>> GetMyLoans()
    {
        try
        {
            var userId = GetCurrentUserId();
            var loans = await _loanService.GetUserLoansAsync(userId);
            return Ok(loans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user loans");
            return StatusCode(500, new { message = "Error al obtener tus préstamos" });
        }
    }

    /// <summary>
    /// Obtiene un préstamo específico por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoanResponseDto>> GetLoanById(Guid id)
    {
        try
        {
            var loan = await _loanService.GetLoanByIdAsync(id);
            
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();
            
            if (loan.UserId != userId && userRole != "Admin")
            {
                return Forbid();
            }
            
            return Ok(loan);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving loan {LoanId}", id);
            return StatusCode(500, new { message = "Error al obtener el préstamo" });
        }
    }

    /// <summary>
    /// Crea una nueva solicitud de préstamo
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoanResponseDto>> CreateLoan([FromBody] CreateLoanRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var loan = await _loanService.CreateLoanAsync(userId, request);
            return CreatedAtAction(nameof(GetLoanById), new { id = loan.Id }, loan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating loan");
            return StatusCode(500, new { message = "Error al crear la solicitud de préstamo" });
        }
    }

    /// <summary>
    /// Procesa un préstamo (aprobar/rechazar) - solo administradores
    /// </summary>
    [HttpPut("{id}/process")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoanResponseDto>> ProcessLoan(Guid id, [FromBody] ProcessLoanRequestDto request)
    {
        try
        {
            var adminId = GetCurrentUserId();
            var loan = await _loanService.ProcessLoanAsync(id, adminId, request);
            return Ok(loan);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing loan {LoanId}", id);
            return StatusCode(500, new { message = "Error al procesar el préstamo" });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim!);
    }

    private string GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
    }
}
