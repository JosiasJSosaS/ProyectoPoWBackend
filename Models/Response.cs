using System;
using System.Collections.Generic;

namespace ProyectoPoWBackend.Models;

public partial class Response
{
    public string Content { get; set; } = null!;

    public int IdResponse { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual User User { get; set; } = null!;
}
