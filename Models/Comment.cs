using System;
using System.Collections.Generic;

namespace ProyectoPoWBackend.Models;

public partial class Comment
{
    public string Content { get; set; } = null!;

    public int IdComment { get; set; }

    public int MovieId { get; set; }

    public int? ResponsesId { get; set; }

    public int UserId { get; set; }

    public virtual Movie Movie { get; set; } = null!;

    public virtual Response? Responses { get; set; }

    public virtual User User { get; set; } = null!;
}
