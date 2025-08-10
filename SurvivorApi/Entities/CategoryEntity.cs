using System;
using System.ComponentModel.DataAnnotations;

namespace SurvivorApi.Entities
{
    public class CategoryEntity : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation property (one-to-many)
        public ICollection<CompetitorEntity> Competitors { get; set; } = new List<CompetitorEntity>();
    }
}


