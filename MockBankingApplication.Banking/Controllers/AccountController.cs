using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MockBankingApplication.Banking.DTOs;
using MockBankingApplication.Banking.Services;

namespace MockBankingApplication.Banking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        // 🌟 Dependency Injection
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // 1. POST: api/account/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequestDto request)
        {
            if (request.InitialDeposit < 0)
            {
                return BadRequest("Initial deposit cannot be negative.");
            }

            // 🌟 MATCH THE SERVICE signature: Pass strings/decimals, let the service layer handle the instantiation
            var createdAccount = await _accountService.CreateAccountAsync(request.OwnerName, request.InitialDeposit);

            // 🌟 DTO PROTECTION: Map the saved entity back to a clean response DTO to return
            var response = new AccountResponseDto
            {
                Id = createdAccount.Id,
                AccountNumber = createdAccount.AccountNumber,
                OwnerName = createdAccount.OwnerName,
                Balance = createdAccount.Balance
            };

            return CreatedAtAction(nameof(GetAccount), new { id = response.Id }, response);
        }

        // 2. GET: api/account/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount(Guid id)
        {
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound($"Account with ID {id} does not exist.");
            }

            // 🌟 DTO PROTECTION: Map to Response DTO so we never expose raw database model entities over the network
            var response = new AccountResponseDto
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                OwnerName = account.OwnerName,
                Balance = account.Balance
            };

            return Ok(response);
        }

        // 3. POST: api/account/transfer
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferRequestDto request) // 🌟 Map to your new TransferRequestDto file!
        {
            var success = await _accountService.TransferFundsAsync(
                request.SourceAccountId,
                request.DestinationAccountId,
                request.Amount
            );

            if (!success)
            {
                return BadRequest("Transfer failed. Verify account details and balances.");
            }

            return Ok(new { message = "Transfer completed successfully!" });
        }
    }
}