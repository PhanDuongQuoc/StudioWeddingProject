using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.UserPageDTOs.PaymentDTOs;
using StudioWeddingServer.Services.UserPageServices.PaymentServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    private Guid? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var userId) ? userId : null;
    }

    [HttpGet("booking/{bookingCode}")]
    public async Task<ActionResult<PaymentSummaryResponse>> GetBookingPaymentSummary(
        string bookingCode,
        [FromQuery] string? phone = null)
    {
        var result = await _paymentService.GetBookingPaymentSummaryAsync(bookingCode, GetCurrentUserId(), phone);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<CreatePaymentResponse>> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        var result = await _paymentService.CreatePaymentAsync(GetCurrentUserId(), request);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("{paymentId:long}/confirm-demo")]
    public async Task<ActionResult<PaymentSummaryResponse>> ConfirmDemoPayment(
        long paymentId,
        [FromBody] ConfirmPaymentDemoRequest? request = null)
    {
        var result = await _paymentService.ConfirmDemoPaymentAsync(paymentId, GetCurrentUserId(), request?.Phone);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
