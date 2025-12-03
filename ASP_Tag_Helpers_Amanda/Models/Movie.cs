using System;
using System.ComponentModel.DataAnnotations;

namespace ASP_Tag_Helpers_Amanda.Models
{
    public class Movie
    {
        public int ID { get; set; }

        public string Title { get; set; }

        [Required] // Para validar que la fecha no quede vacía
        public DateTime ReleaseDate { get; set; }

        public decimal Price { get; set; }
    }
}
