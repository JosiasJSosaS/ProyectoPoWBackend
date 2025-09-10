using System;
using System.Collections.Generic;

namespace ProyectoPoWBackend.Models;

public partial class Role
{
    public int IdRole { get; set; }

    public string Name { get; set; } = null!;

    public string? Permissions { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
