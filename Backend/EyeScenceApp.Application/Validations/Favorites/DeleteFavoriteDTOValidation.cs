
using EyeScenceApp.Application.DTOs.Favorites;
using EyeScenceApp.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.Validations.Favorites
{
    public class DeleteFavoriteDTOValidation : AbstractValidator<DeleteDigitalContentToUserFavoriteListDTO>
    {
        public DeleteFavoriteDTOValidation() {

           

        }
    }
}
