using FintechLedger.Application.Transactions.Commands;
using FintechLedger.Application.Transactions.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FintechLedger.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class AccountsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public AccountsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    /// <summary>
    /// Creates a new financial ledger account with an initial balance.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request, CancellationToken ct)
    {
        var account = await _transactionService.CreateAccountAsync(request, ct);
        return CreatedAtAction(nameof(GetAccountById), new { id = account.Id }, account);
    }

    /// <summary>
    /// Fetches an account by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAccountById(Guid id, CancellationToken ct)
    {
        var account = await _transactionService.GetAccountAsync(id, ct);
        if (account == null)
            return NotFound(new ProblemDetails { Status = 404, Title = "Account Not Found", Detail = $"Account with ID '{id}' was not found." });

        return Ok(account);
    }

    /// <summary>
    /// Retrieves recent transaction history for an account.
    /// </summary>
    [HttpGet("{id:guid}/transactions")]
    [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountTransactions(Guid id, CancellationToken ct)
    {
        var transactions = await _transactionService.GetAccountTransactionsAsync(id, ct);
        return Ok(transactions);
    }
}
