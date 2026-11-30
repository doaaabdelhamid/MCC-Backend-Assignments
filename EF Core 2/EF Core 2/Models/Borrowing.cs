using System;
using System.Collections.Generic;

namespace EF_Core_2.Models;

public partial class Borrowing
{
    public int BorrowingId { get; set; }

    public DateOnly BorrowDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public int BookId { get; set; }

    public int MemberId { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
}
