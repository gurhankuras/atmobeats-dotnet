using Microsoft.EntityFrameworkCore;
using mobil.Data;
using mobil.Dto;

namespace mobil.Services;

public class GenreService
{
    private readonly ILogger<GenreService> _logger;
    private readonly ApplicationDbContext  _dbContext;
    public GenreService(ILogger<GenreService> logger, ApplicationDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public Task<List<GenreDto>> GetGenres(string languageCode)
    {
        return _dbContext.GenreTranslations
            .AsNoTracking()
            .Include(x => x.Genre)
            .Where(x => x.Genre.IsActive && x.LanguageCode == languageCode)
            .OrderBy(x => x.Name)
            .Select(x => new GenreDto
            {
                Id = x.GenreId,
                Key = x.Genre.Key,
                Seed = x.Genre.Seed,
                Name = x.Name,
                Description = x.Description,
            })
            .ToListAsync();
    }

}