using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCards.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly BornDate { get; set; }
        public string Nationality { get; set; } = null!;
    }
}
