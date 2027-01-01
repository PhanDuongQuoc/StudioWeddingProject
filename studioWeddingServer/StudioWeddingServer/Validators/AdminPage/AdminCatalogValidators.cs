using FluentValidation;
using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Validators.AdminPage;

public class UpsertServiceRequestValidator : AbstractValidator<UpsertServiceRequest>
{
    public UpsertServiceRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên dịch vụ không được để trống.")
            .MaximumLength(200).WithMessage("Tên dịch vụ không được vượt quá 200 ký tự.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Giá dịch vụ không hợp lệ.");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0).WithMessage("Thời lượng dịch vụ phải lớn hơn 0 phút.")
            .When(x => x.DurationMinutes.HasValue);
    }
}

public class UpsertPackageRequestValidator : AbstractValidator<UpsertPackageRequest>
{
    public UpsertPackageRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên gói cưới không được để trống.")
            .MaximumLength(200).WithMessage("Tên gói cưới không được vượt quá 200 ký tự.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Giá gói cưới không hợp lệ.");

        RuleForEach(x => x.Services).ChildRules(item =>
        {
            item.RuleFor(s => s.ServiceId)
                .GreaterThan(0).WithMessage("Mã dịch vụ trong gói không hợp lệ.");
            item.RuleFor(s => s.Quantity)
                .GreaterThan(0).WithMessage("Số lượng dịch vụ trong gói phải lớn hơn 0.");
        }).When(x => x.Services != null && x.Services.Count > 0);
    }
}

