using System;
using System.Collections.Generic;

namespace ProyectoPoWBackend.Models;

public partial class Movie
{
    public string? CoverPath { get; set; }

    public int ExternalId { get; set; }

    public int IdMovie { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
}
