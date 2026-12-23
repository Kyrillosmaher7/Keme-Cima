
using EyeScenceApp.Application.DTOs.Celebirty;
using EyeScenceApp.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.Validations.Actors
{
    public class UpdateActorDTOValidation : AbstractValidator<CreateCelebrityDTO>
    {
        public UpdateActorDTOValidation() { 
          
            // RuleFor(actor => actor.Id)
            //     .NotEmpty().WithMessage("Actor ID is required.")
            //     .NotEqual(Guid.Empty).WithMessage("Actor ID cannot be an empty GUID.");
            RuleFor(actor => actor.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

            RuleFor(actor => actor.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

            RuleFor(actor => actor.Bio)
                .MaximumLength(500).WithMessage("Bio cannot exceed 500 characters.");

            RuleFor(actor => actor.BirthDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Birth date cannot be in the future.");

        
            RuleFor(actor=>actor.Nationality)
                .IsInEnum()
                .WithMessage("Nationality Must be Valid Type And Not Null");


        }
    }
}
