using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Shared.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Isbn { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int? PublishedYear { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
