using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCards.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string OriginalName { get; set; } = null!;
        public TimeSpan Duration { get; set; }
        public string Genre { get; set; } = null!;
        public string Summary { get; set; } = null!;
        public DateOnly Date { get; set; }
        public decimal Imdb { get; set; }
    }
}
