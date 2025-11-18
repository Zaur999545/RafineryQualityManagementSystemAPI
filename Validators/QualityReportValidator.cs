using FluentValidation;
using RafineryQualityManamentSystemAPI.Models;

namespace RafineryQualityManamentSystemAPI.Validators
{
    public class QualityReportValidator : AbstractValidator<QualityReport>
    {
        public QualityReportValidator()
        {
            RuleFor(x => x.ReportName)
                .NotEmpty().WithMessage("Report adı boş ola bilməz.")
                .MaximumLength(150).WithMessage("Report adı 150 simvoldan uzun ola bilməz.");

            RuleFor(x => x.Status)
                .MaximumLength(50).WithMessage("Status 50 simvoldan uzun ola bilməz.")
                .When(x => !string.IsNullOrEmpty(x.Status));

            RuleFor(x => x.CreatedAt)
                .NotEmpty().WithMessage("CreatedAt tarixi tələb olunur.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("CreatedAt gələcək tarix ola bilməz.");

            RuleFor(x => x.AreaId)
                .GreaterThan(0).WithMessage("Area seçilməlidir.");

            RuleFor(x => x.EquipmentId)
                .GreaterThan(0).WithMessage("Equipment seçilməlidir.");
        }
    }
}
