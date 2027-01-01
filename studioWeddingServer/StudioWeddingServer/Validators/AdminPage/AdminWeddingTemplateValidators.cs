using FluentValidation;
using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Validators.AdminPage;

public class UpsertAdminWeddingTemplateRequestValidator : AbstractValidator<UpsertAdminWeddingTemplateRequest>
{
    public UpsertAdminWeddingTemplateRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Vui lòng nhập Tên mẫu thiệp cưới.")
            .MaximumLength(180).WithMessage("Tên mẫu thiệp không được vượt quá 180 ký tự.");

        RuleFor(x => x.TemplateKey)
            .NotEmpty().WithMessage("Vui lòng nhập Mã templateKey.")
            .MaximumLength(80).WithMessage("Mã templateKey không được vượt quá 80 ký tự.")
            .Matches("^[a-zA-Z0-9_-]+$").WithMessage("Mã templateKey chỉ được chứa chữ cái, số, dấu gạch ngang (-) hoặc gạch dưới (_).");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Giá mẫu thiệp không hợp lệ.");
    }
}

public class UpdateCoupleWeddingStatusRequestValidator : AbstractValidator<UpdateCoupleWeddingStatusRequest>
{
    private static readonly string[] AllowedStatuses = ["DRAFT", "PUBLISHED", "ARCHIVED"];

    public UpdateCoupleWeddingStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Vui lòng chọn trạng thái trang cưới.")
            .Must(st => !string.IsNullOrWhiteSpace(st) && AllowedStatuses.Contains(st.Trim().ToUpperInvariant()))
            .WithMessage("Trạng thái chỉ nhận DRAFT, PUBLISHED hoặc ARCHIVED.");
    }
}

