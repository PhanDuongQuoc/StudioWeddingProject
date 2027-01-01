using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.AdminPageDTOs;
using StudioWeddingServer.Services.AdminPageServices.AdminPaymentServices;

namespace StudioWeddingServer.Controllers.AdminPageControllers;

[ApiController]
[Route("api/admin/payment")]
[Authorize(Roles = "ADMIN,STAFF,Admin,Staff")]
public class AdminPaymentController : ControllerBase
{
    private readonly IAdminPaymentService _paymentService;

    public AdminPaymentController(IAdminPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedAdminResponse<AdminPaymentRowDto>>> GetPayments(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? method = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _paymentService.GetPaymentsAsync(search, status, method, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpPost("record")]
    public async Task<IActionResult> RecordPayment([FromBody] AdminRecordPaymentRequest request)
    {
        await _paymentService.RecordPaymentAsync(request);
        return Ok(new { success = true, message = "Ghi nhận giao dịch thanh toán thành công!" });
    }

    [HttpPut("{paymentId:long}/status")]
    public async Task<IActionResult> UpdateStatus(long paymentId, [FromBody] UpdatePaymentStatusRequest request)
    {
        await _paymentService.UpdateStatusAsync(paymentId, request);
        return Ok(new { success = true, message = "Cập nhật trạng thái thanh toán thành công!" });
    }
}
