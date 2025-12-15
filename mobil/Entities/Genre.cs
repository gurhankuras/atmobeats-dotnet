using mobil.Data;

namespace mobil.Entities;

public class Genre: AuditableEntity
{
    public long Id { get; set; }
    public string Key { get; set; }
    public string Seed { get; set; }
    
    public Genre? ParentGenre { get; set; }
    public long? ParentGenreId { get; set; }
    
    public bool IsActive { get; set; }
}