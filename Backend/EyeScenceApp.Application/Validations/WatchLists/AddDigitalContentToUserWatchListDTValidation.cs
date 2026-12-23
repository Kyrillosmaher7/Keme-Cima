
using EyeScenceApp.Application.DTOs.WatchList;
using EyeScenceApp.Domain.Enums;
using FluentValidation;


namespace EyeScenceApp.Application.Validations.WatchList
{
    public class AddDigitalContentToUserWatchListDTValidation : AbstractValidator<AddDigitalContentToUserWatchListDTO>
    {
        public AddDigitalContentToUserWatchListDTValidation() { 
          
           

            RuleFor(dto => dto.UserId)
                .NotEmpty().WithMessage("User ID is required.")
                .MaximumLength(50).WithMessage("User ID cannot exceed 50 characters.");
            RuleFor(dto => dto.DigitalContentId)
                .NotEmpty().WithMessage("Digital Content ID is required.")
                .Must(id => id != Guid.Empty).WithMessage("Digital Content ID cannot be an empty GUID.");
        }
    }
}
