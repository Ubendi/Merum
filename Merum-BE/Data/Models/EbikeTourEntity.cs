using Merum_BE.Data.Context;
using Merum_BE.Data.Mapping;
using Merum_BE.DTO;
using System.ComponentModel.DataAnnotations;

namespace Merum_BE.Data.Models
{
    public class EbikeTourEntity
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Required]
        public string Stops { get; set; } = null!;
        public string? PicturePath { get; set; }
        [Required]
        public double DistanceKm { get; set; }
        [Required]
        public TimeSpan Duration { get; set; }
        public string? Difficulty { get; set; }
        public double? ElevationGain { get; set; }
        public double? ElevationLoss { get; set; }
    }

    public interface IEbikeTourRepository
    {
        List<BaseEbikeTourDTO> GetAllEbikeTours();
        BaseEbikeTourDTO GetEbikeTourById(int id);
    }

    public class EbikeTourRepository : IEbikeTourRepository
    {
        private readonly MerumDbContext _dbContext;
        public EbikeTourRepository(MerumDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<BaseEbikeTourDTO> GetAllEbikeTours()
        {
            var ebikeTourEntities = _dbContext.Set<EbikeTourEntity>().ToList();
            return MerumMapper.ToEbikeTourDtos(ebikeTourEntities);
        }
        public BaseEbikeTourDTO GetEbikeTourById(int id)
        {
            var ebikeTourEntity = _dbContext.Set<EbikeTourEntity>().Find(id);
            if (ebikeTourEntity == null)
            {
                throw new KeyNotFoundException($"Ebike tour with ID {id} not found.");
            }
            return MerumMapper.ToDto(ebikeTourEntity);
        }
    }
}
