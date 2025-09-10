using System;
using System.Collections.Generic;

namespace ProyectoPoWBackend.Models;

public partial class Playlist
{
    public string CreatedBy { get; set; } = null!;

    public int IdPlaylist { get; set; }

    public int? MoviesId { get; set; }

    public string Name { get; set; } = null!;

    public virtual Movie? Movies { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
