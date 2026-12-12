
using Example.Application.UserProfiles.DTOs;
using FluentValidation;

namespace Example.Application.UserProfiles.Validators
{
    public class CreateUserProfileValidator : AbstractValidator<CreateUserProfilesRequest>
    {
        private const int MaxBase64Length = 2_800_000;
        public CreateUserProfileValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("กรุณาระบุชื่อ")
                .MaximumLength(100).WithMessage("ชื่อยาวเกิน 100 ตัวอักษร");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("กรุณาระบุนามสกุล")
                .MaximumLength(100).WithMessage("นามสกุลยาวเกิน 100 ตัวอักษร");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("กรุณาระบุอีเมล")
                .EmailAddress().WithMessage("รูปแบบอีเมลไม่ถูกต้อง")
                .MaximumLength(100).WithMessage("อีเมลยาวเกิน 100 ตัวอักษร");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("กรุณาระบุเบอร์โทร");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("เบอร์โทรยาวเกิน 20 ตัวอักษร")
                .Matches(@"^[0-9+\-\s()]*$").WithMessage("รูปแบบเบอร์โทรไม่ถูกต้อง")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

            RuleFor(x => x.Occupation)
                .NotEmpty().WithMessage("กรุณาระบุอาชีพ");

            RuleFor(x => x.Occupation)
                .MaximumLength(150).WithMessage("อาชีพยาวเกิน 150 ตัวอักษร")
                .When(x => !string.IsNullOrWhiteSpace(x.Occupation));

            RuleFor(x => x.ProfileImg)
                .NotEmpty().WithMessage("กรุณาแนบรูปภาพ");

            RuleFor(x => x.ProfileImg)
                .MaximumLength(MaxBase64Length).WithMessage("รูปภาพมีขนาดใหญ่เกินกำหนด")
                .Must(BeValidBase64Image).WithMessage("รูปแบบ Base64 ของรูปภาพไม่ถูกต้อง")
                .When(x => !string.IsNullOrWhiteSpace(x.ProfileImg));

            RuleFor(x => x.Sex)
                .NotEmpty().WithMessage("กรุณาระบุเพศ")
                .MaximumLength(1).WithMessage("เพศยาวเกิน 1 ตัวอักษร");
        }

        private static bool BeValidBase64Image(string? base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return false;

            var trimmed = base64.Trim();
            var payload = trimmed;

            var commaIndex = trimmed.IndexOf(',');
            if (commaIndex >= 0)
            {
                var header = trimmed[..commaIndex];
                if (!header.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) ||
                    !header.EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                payload = trimmed[(commaIndex + 1)..];
            }

            payload = payload.Trim();
            if (string.IsNullOrEmpty(payload))
                return false;

            var buffer = new byte[payload.Length];
            return Convert.TryFromBase64String(payload, buffer, out _);
        }
    }
}