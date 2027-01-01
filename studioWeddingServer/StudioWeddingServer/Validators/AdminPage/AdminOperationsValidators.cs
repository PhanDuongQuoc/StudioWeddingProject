using FluentValidation;
using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Validators.AdminPage;

public class UpsertBannerRequestValidator : AbstractValidator<UpsertBannerRequest>
{
    public UpsertBannerRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tiêu đề Banner không được để trống.")
            .MaximumLength(200).WithMessage("Tiêu đề Banner không được vượt quá 200 ký tự.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate!.Value)
            .WithMessage("Ngày kết thúc Banner phải lớn hơn hoặc bằng ngày bắt đầu.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}

public class UpsertImageBannerRequestValidator : AbstractValidator<UpsertImageBannerRequest>
{
    public UpsertImageBannerRequestValidator()
    {
        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Đường dẫn ảnh Banner không được để trống.");
    }
}

public class AdminLoginRequestValidator : AbstractValidator<AdminLoginRequest>
{
    public AdminLoginRequestValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty().WithMessage("Vui lòng nhập tài khoản hoặc email quản trị.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Vui lòng nhập mật khẩu.");
    }
}

public class UpdateBookingStatusRequestValidator : AbstractValidator<UpdateBookingStatusRequest>
{
    private static readonly string[] Allowed = ["PENDING", "CONFIRMED", "IN_PROGRESS", "COMPLETED", "CANCELLED"];

    public UpdateBookingStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Vui lòng chọn trạng thái đơn đặt lịch.")
            .Must(s => !string.IsNullOrWhiteSpace(s) && Allowed.Contains(s.Trim().ToUpperInvariant()))
            .WithMessage("Trạng thái đơn đặt lịch không hợp lệ.");
    }
}

public class UpdateBookingAdjustmentRequestValidator : AbstractValidator<UpdateBookingAdjustmentRequest>
{
    public UpdateBookingAdjustmentRequestValidator()
    {
        RuleFor(x => x.DiscountAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Số tiền giảm giá không được âm.");

        RuleFor(x => x.DepositAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Số tiền cọc không được âm.")
            .When(x => x.DepositAmount.HasValue);
    }
}

public class AdminRecordPaymentRequestValidator : AbstractValidator<AdminRecordPaymentRequest>
{
    private static readonly string[] AllowedMethods = ["CASH", "BANK_TRANSFER", "CARD", "MOMO", "VNPAY", "OTHER"];
    private static readonly string[] AllowedStatuses = ["PENDING", "PAID", "FAILED", "REFUNDED"];

    public AdminRecordPaymentRequestValidator()
    {
        RuleFor(x => x.BookingCode)
            .NotEmpty().WithMessage("Vui lòng nhập mã đơn đặt lịch.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Số tiền thanh toán phải lớn hơn 0.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("Vui lòng chọn phương thức thanh toán.")
            .Must(m => !string.IsNullOrWhiteSpace(m) && AllowedMethods.Contains(m.Trim().ToUpperInvariant()))
            .WithMessage("Phương thức thanh toán không hợp lệ.");

        RuleFor(x => x.PaymentStatus)
            .NotEmpty().WithMessage("Vui lòng chọn trạng thái thanh toán.")
            .Must(s => !string.IsNullOrWhiteSpace(s) && AllowedStatuses.Contains(s.Trim().ToUpperInvariant()))
            .WithMessage("Trạng thái thanh toán không hợp lệ.");
    }
}

public class UpdatePaymentStatusRequestValidator : AbstractValidator<UpdatePaymentStatusRequest>
{
    private static readonly string[] AllowedStatuses = ["PENDING", "PAID", "FAILED", "REFUNDED"];

    public UpdatePaymentStatusRequestValidator()
    {
        RuleFor(x => x.PaymentStatus)
            .NotEmpty().WithMessage("Vui lòng chọn trạng thái thanh toán.")
            .Must(s => !string.IsNullOrWhiteSpace(s) && AllowedStatuses.Contains(s.Trim().ToUpperInvariant()))
            .WithMessage("Trạng thái thanh toán không hợp lệ.");
    }
}

public class UpdateContactStatusRequestValidator : AbstractValidator<UpdateContactStatusRequest>
{
    private static readonly string[] AllowedStatuses = ["NEW", "CONTACTED", "IN_PROGRESS", "RESOLVED", "CLOSED"];

    public UpdateContactStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Vui lòng chọn trạng thái tư vấn.")
            .Must(s => !string.IsNullOrWhiteSpace(s) && AllowedStatuses.Contains(s.Trim().ToUpperInvariant()))
            .WithMessage("Trạng thái yêu cầu tư vấn không hợp lệ.");
    }
}

public class CreateAdminAccountRequestValidator : AbstractValidator<CreateAdminAccountRequest>
{
    public CreateAdminAccountRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Tên đăng nhập không được để trống.")
            .MinimumLength(3).WithMessage("Tên đăng nhập phải có ít nhất 3 ký tự.")
            .MaximumLength(80).WithMessage("Tên đăng nhập không được vượt quá 80 ký tự.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Địa chỉ email không được để trống.")
            .EmailAddress().WithMessage("Địa chỉ email không hợp lệ.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Mật khẩu không được để trống.")
            .MinimumLength(6).WithMessage("Mật khẩu phải có ít nhất 6 ký tự.");

        RuleFor(x => x.RoleIds)
            .NotNull().WithMessage("Vui lòng chọn ít nhất một vai trò cho tài khoản.")
            .Must(ids => ids != null && ids.Count > 0)
            .WithMessage("Vui lòng chọn ít nhất một vai trò cho tài khoản.");
    }
}

public class UpdateAccountRolesRequestValidator : AbstractValidator<UpdateAccountRolesRequest>
{
    public UpdateAccountRolesRequestValidator()
    {
        RuleFor(x => x.RoleIds)
            .NotNull().WithMessage("Tài khoản phải có ít nhất một vai trò.")
            .Must(ids => ids != null && ids.Count > 0)
            .WithMessage("Tài khoản phải có ít nhất một vai trò.");
    }
}

public class ResetAccountPasswordRequestValidator : AbstractValidator<ResetAccountPasswordRequest>
{
    public ResetAccountPasswordRequestValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Mật khẩu mới không được để trống.")
            .MinimumLength(6).WithMessage("Mật khẩu mới phải có ít nhất 6 ký tự.");
    }
}

public class AdminChatBotRequestValidator : AbstractValidator<AdminChatBotRequest>
{
    public AdminChatBotRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Vui lòng nhập nội dung câu hỏi cho Trợ lý Quản trị.");
    }
}
