using mobil.Data;

namespace mobil.Entities;

public class GenreTranslation:  AuditableEntity
{
    public long Id { get; set; }
    public Genre Genre { get; set; }
    public long GenreId { get; set; }
    public string LanguageCode { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}