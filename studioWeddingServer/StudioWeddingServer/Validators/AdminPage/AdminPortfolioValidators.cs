using FluentValidation;
using StudioWeddingServer.DTOs.AdminPageDTOs;

namespace StudioWeddingServer.Validators.AdminPage;

public class UpsertPortfolioCategoryRequestValidator : AbstractValidator<UpsertPortfolioCategoryRequest>
{
    public UpsertPortfolioCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên danh mục không được để trống.")
            .MaximumLength(150).WithMessage("Tên danh mục không được vượt quá 150 ký tự.");

        RuleFor(x => x.Slug)
            .MaximumLength(160).WithMessage("Slug không được vượt quá 160 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));
    }
}

public class UpsertAlbumRequestValidator : AbstractValidator<UpsertAlbumRequest>
{
    public UpsertAlbumRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tiêu đề Album không được để trống.")
            .MaximumLength(200).WithMessage("Tiêu đề Album không được vượt quá 200 ký tự.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Danh mục Album hợp lệ.");

        RuleFor(x => x.Slug)
            .MaximumLength(220).WithMessage("Slug Album không được vượt quá 220 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));
    }
}

public class CreatePhotoRequestValidator : AbstractValidator<CreatePhotoRequest>
{
    public CreatePhotoRequestValidator()
    {
        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Đường dẫn ảnh không được để trống.");

        RuleFor(x => x.Caption)
            .MaximumLength(300).WithMessage("Chú thích ảnh không được vượt quá 300 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Caption));
    }
}

public class BulkCreatePhotosRequestValidator : AbstractValidator<BulkCreatePhotosRequest>
{
    public BulkCreatePhotosRequestValidator()
    {
        RuleFor(x => x.Photos)
            .NotNull().WithMessage("Danh sách ảnh tải lên đang trống.")
            .Must(list => list != null && list.Any(p => !string.IsNullOrWhiteSpace(p.ImageUrl)))
            .WithMessage("Danh sách ảnh tải lên phải có ít nhất 1 ảnh hợp lệ.");
    }
}

