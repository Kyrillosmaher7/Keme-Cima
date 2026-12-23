using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.DTOs.Genres
{
    public class CreateGenreDTO
    {
        public string NameAr { get; set; }
        public string? PosterUrl { get; set; }
    }
}
