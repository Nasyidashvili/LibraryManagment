using Library.Shared.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Shared.Models
{
    public class BookCopies
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string? InventoryCode { get; set; }
        public CopyStatus Status { get; set; }
    }
}
