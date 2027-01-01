using FluentValidation;
using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Validators.AdminPage;

public class SaveVideoCategoryRequestValidator : AbstractValidator<SaveVideoCategoryRequest>
{
    public SaveVideoCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Vui lòng nhập tên danh mục video.")
            .MaximumLength(150).WithMessage("Tên danh mục video không được vượt quá 150 ký tự.");
    }
}

public class SaveWeddingVideoRequestValidator : AbstractValidator<SaveWeddingVideoRequest>
{
    private static readonly string[] AllowedSources = ["YOUTUBE", "VIMEO", "UPLOAD"];

    public SaveWeddingVideoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Vui lòng nhập tiêu đề video cưới.")
            .MaximumLength(220).WithMessage("Tiêu đề video không được vượt quá 220 ký tự.");

        RuleFor(x => x.VideoUrl)
            .NotEmpty().WithMessage("Vui lòng nhập đường dẫn video (YouTube, Vimeo hoặc MP4).");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Vui lòng chọn danh mục video hợp lệ.");

        RuleFor(x => x.VideoSource)
            .Must(src => string.IsNullOrWhiteSpace(src) || AllowedSources.Contains(src.Trim().ToUpperInvariant()))
            .WithMessage("Nguồn video chỉ hỗ trợ YOUTUBE, VIMEO hoặc UPLOAD.");

        RuleFor(x => x.DurationSeconds)
            .GreaterThanOrEqualTo(0).WithMessage("Thời lượng video không hợp lệ.");
    }
}

