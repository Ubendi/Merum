using Merum_BE.Data.Context;
using Merum_BE.Data.Mapping;
using Merum_BE.DTO;
using System.ComponentModel.DataAnnotations;

namespace Merum_BE.Data.Models
{
    public class GrapeVarietyEntity
    {
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
    }

    public interface IGrapeVarietyRepository
    {
        List<GrapeVarietyDTO> GetAllGrapeVarieties();
        List<GrapeVarietyDTO> GetGrapeVarietiesByIdList(int[] ids);
        GrapeVarietyDTO GetGrapeVarietyById(int id);
    }

    public class GrapeVarietyRepository(MerumDbContext dbContext) : IGrapeVarietyRepository
    {
        private readonly MerumDbContext _dbContext = dbContext;

        public List<GrapeVarietyDTO> GetAllGrapeVarieties()
        {
            var grapeVarietyEntities = _dbContext.Set<GrapeVarietyEntity>().ToList();
            return MerumMapper.ToGrapeVarietyDtos(grapeVarietyEntities);
        }

        public GrapeVarietyDTO GetGrapeVarietyById(int id)
        {
            var grapeVarietyEntity = _dbContext.Set<GrapeVarietyEntity>().FirstOrDefault(gv => gv.Id == id);
            return grapeVarietyEntity == null
                ? throw new KeyNotFoundException($"GrapeVariety with ID {id} not found.")
                : MerumMapper.ToDto(grapeVarietyEntity);
        }

        public List<GrapeVarietyDTO> GetGrapeVarietiesByIdList(int[] ids)
        {
            var grapeVarietyDtos = new List<GrapeVarietyDTO>();
            foreach (int id in ids)
            {
                grapeVarietyDtos.Add(GetGrapeVarietyById(id));
            }
            return grapeVarietyDtos;
        }
    }
}
