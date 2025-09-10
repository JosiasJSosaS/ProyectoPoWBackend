using System;
using System.Collections.Generic;

namespace ProyectoPoWBackend.Models;

public partial class User
{
    public sbyte Active { get; set; }

    public DateTime Created { get; set; }

    public string Email { get; set; } = null!;

    public int IdUser { get; set; }

    public string Name { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? PlaylistsId { get; set; }

    public int RoleId { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Playlist? Playlists { get; set; }

    public virtual ICollection<Response> Responses { get; set; } = new List<Response>();

    public virtual Role Role { get; set; } = null!;
}
