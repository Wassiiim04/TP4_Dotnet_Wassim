using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetTP.Models
{
    public class Movie
    {
        public int Id {get;set;}
        [Required(ErrorMessage = "Le nom du film est obligatoire.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
        public string? Name {get;set;}
        public bool IsAvailable { get; set; } = true;
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}
