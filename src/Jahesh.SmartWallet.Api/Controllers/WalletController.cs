using Asp.Versioning;
using Jahesh.SmartWallet.Api.Helper;
using Jahesh.SmartWallet.Application.Models;
using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.CreateWallet;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Application.Models.WalletModels.Purchase;
using Jahesh.SmartWallet.Domain.Common;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Jahesh.SmartWallet.Api.Controllers
{
    /// <summary>
    /// Controller for managing wallet-related operations.
    /// </summary>
    [ApiVersion(1)]
    public class WalletController(ILogger<WalletController> logger, IMediator mediator) : BaseController
    {
        /// <summary>
        /// Retrieves a wallet by its ID.
        /// </summary>
        /// <param name="walletId">The ID of the wallet.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The wallet details or an error response.</returns>
        [HttpGet(template: "{walletId}", Name = "GetWallet")]
        [ProducesResponseType(typeof(WalletDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceQueryResult<WalletDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(Guid walletId, CancellationToken ct)
        {
            var walletGetQuery = new GetWalletQuery(walletId);
            var wallet = await mediator.Send(walletGetQuery, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Creates a new wallet.
        /// </summary>
        /// <param name="request">The request containing wallet creation details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created wallet details or an error response.</returns>
        [HttpPost(Name = "CreateWallet")]
        [ProducesResponseType(typeof(CreateWalletResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceCommandResult<CreateWalletResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateWallet([FromBody] CreateWalletRequestModel request, CancellationToken ct)
        {
            var command = new CreateWalletCommand(request.UserUniqueId, HttpContext.User.Claims.FirstOrDefault(x => x.Type == "OwnerId")?.Value, request.PolicyId, request.CurrencyCode ?? Currency.IRR);
            var wallet = await mediator.Send(command, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Creates a new pocket for selected wallet.
        /// </summary>
        /// <param name="request">The request containing wallet pocket details including Policy and PocketName.</param>
        /// <param name="walletId">WalletId to create a new pocket</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created wallet details or an error response.</returns>
        [HttpPost(template: "{walletId}/pocket", Name = "CreatePocket")]
        [ProducesResponseType(typeof(CreatePocketResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceCommandResult<CreatePocketResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreatePocket([FromBody] CreatePocketRequestDto request, Guid walletId, CancellationToken ct)
        {
            var command = new CreatePocketCommand(
                walletId,
                request.PolicyId,
                request.PocketName,
                request.InitialBalance);
            var wallet = await mediator.Send(command, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Deposits an amount into a wallet.
        /// </summary>
        /// <param name="walletId">The ID of the wallet.</param>
        /// <param name="request">The deposit request details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The deposit details or an error response.</returns>
        [HttpPost(template: "{walletId}/deposit", Name = "Deposit")]
        [ProducesResponseType(typeof(WalletDepositResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceCommandResult<WalletDepositResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Deposit([FromRoute] Guid walletId, [FromBody] WalletDepositRequestDto request, CancellationToken ct)
        {
            var walletDepositCommand = DepositChainContext.Create(walletId, request.Amount, request.Description, request.TrackingId, request.PocketId, request.CurrencyCode);
            var wallet = await mediator.Send(walletDepositCommand, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Withdraws an amount from a wallet.
        /// </summary>
        /// <param name="walletId">The ID of the wallet.</param>
        /// <param name="request">The withdrawal request details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The withdrawal details or an error response.</returns>
        [HttpPost(template: "{walletId}/withdraw", Name = "Withdraw")]
        [ProducesResponseType(typeof(WalletWithdrawResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceCommandResult<WalletWithdrawResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Withdraw([FromRoute] Guid walletId, [FromBody] WalletWithdrawRequestDto request, CancellationToken ct)
        {
            var walletWithdrawCommand = WithdrawChainContext.Create(walletId, request.Amount, request.Description, request.TrackingId, request.PocketId, request.CurrencyCode);
            var wallet = await mediator.Send(walletWithdrawCommand, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Transfers an amount between wallets.
        /// </summary>
        /// <param name="request">The transfer request details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The transfer details or an error response.</returns>
        [HttpPost(template: "transfer", Name = "Transfer")]
        [ProducesResponseType(typeof(WalletTransferResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceCommandResult<WalletTransferResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Transfer([FromBody] WalletTransferRequestDto request, CancellationToken ct)
        {
            var transferChainCommand = TransferChainContext.Create(request.SourceWalletId,
            request.DestinationWalletId,
            request.Amount,
            request.Description,
            request.TrackingId,
            request.SourcePocketId,
            request.DestinationPocketId,
            request.CurrencyCode);
            var wallet = await mediator.Send(transferChainCommand, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Purchase
        /// </summary>
        /// <param name="request"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost(template: "purchase", Name = "Purchase")]
        [ProducesResponseType(typeof(WalletPurchaseResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceCommandResult<WalletPurchaseResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Purchase([FromBody] WalletPurchaseRequestDto request, CancellationToken ct)
        {
            var purchaseChainCommand =
                PurchaseChainContext.Create(request.SourceWalletId, request.Amount, request.Description, request.TrackingId, request.SourcePocketId, request.CurrencyCode, request.DestinationWalletUserUniqueId);
            var wallet = await mediator.Send(purchaseChainCommand, ct);
            return OperationResult(wallet);
        }

        /// <summary>
        /// Retrieves the balance of a specific pocket or default pocket from a wallet or within the wallet.
        /// </summary>
        /// <param name="walletId">The ID of the wallet.</param>
        /// <param name="pocketId">The ID of the pocket (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The balance details or an error response.</returns>
        [HttpGet(template: "{walletId}/balance", Name = "GetWalletBalance")]
        [ProducesResponseType(typeof(WalletBalanceResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceQueryResult<WalletBalanceResponseDto>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetWalletBalance([FromRoute] Guid walletId
            , [FromQuery] Guid? pocketId
            , CancellationToken ct)
        {
            var query = new WalletGetBalanceQuery(walletId, pocketId);
            var wallet = await mediator.Send(query, ct);
            return OperationResult(wallet);
        }
    }
}