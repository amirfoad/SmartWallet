using Asp.Versioning;
using Jahesh.SmartWallet.Api.Helper;
using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Helpers;
using Jahesh.SmartWallet.Application.Models;
using Jahesh.SmartWallet.Application.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace Jahesh.SmartWallet.Api.Controllers;

/// <summary>
/// Controller for managing wallet transactions.
/// </summary>
[ApiVersion(1)]
public class TransactionController(ILogger<TransactionController> logger, ITransactionService transactionService) : BaseController
{
    /// <summary>
    /// Retrieves transactions for a specific wallet based on the provided request parameters.
    /// </summary>
    /// <param name="walletId">The ID of the wallet to retrieve transactions for.</param>
    /// <param name="request">The request containing filtering and pagination options.</param>
    /// <param name="ct">The cancellation token to cancel the operation if needed.</param>
    /// <returns>A list of wallet transactions or an error response.</returns>
    [HttpGet(template: "{walletId}/transactions", Name = "GetWalletTransactions")]
    [ProducesResponseType(typeof(WalletTransactionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<WalletTransactionsDto>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetWalletTransactions([FromRoute] Guid walletId, [FromQuery] WalletTransactionsRequestDto request, CancellationToken ct)
    {
        var transactions = await transactionService.GetWalletTransactionsAsync(walletId, request, ct);
        return OperationResult(transactions);
    }

    /// <summary>
    /// Generates a new tracking ID for a transaction.(for test purpose only)
    /// TRK-{UnixTimestamp}-{RandomPart}
    /// </summary>
    /// <returns></returns>
    [HttpGet(template: "generateTrackingId", Name = "GenerateTrackingId")]
    [ProducesResponseType(typeof(TrackingIdDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<TrackingIdDto>), StatusCodes.Status500InternalServerError)]
    public IActionResult GenerateTrackingId()
    {
        var trackingId = TrackingIdHelper.GenerateTrackingId();
        return Ok(new TrackingIdDto(trackingId));
    }
}