using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SurvivorApi.Entities
{
    public class CompetitorEntity : BaseEntity
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        // Foreign Key
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }

        // Navigation property (many-to-one)
        public CategoryEntity? Category { get; set; }
    }
}


