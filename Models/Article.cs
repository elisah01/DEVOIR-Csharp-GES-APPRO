using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GES_APPRO.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La référence est requise")]
        [Display(Name = "Référence")]
        [StringLength(50)]
        public string Reference { get; set; }

        [Required(ErrorMessage = "La désignation est requise")]
        [Display(Name = "Désignation")]
        [StringLength(200)]
        public string Designation { get; set; }

        [Display(Name = "Prix Unitaire")]
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        public decimal PrixUnitaire { get; set; }

        public ICollection<ApprovisionnementArticle> ApprovisionnementArticles { get; set; } = new List<ApprovisionnementArticle>();
    }
}
