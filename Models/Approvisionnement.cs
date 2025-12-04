using System.ComponentModel.DataAnnotations;

namespace GES_APPRO.Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }

        [Required, Display(Name = "Numéro")]
        public string Numero { get; set; }

        [Required, Display(Name = "Fournisseur")]
        public string Fournisseur { get; set; }

        [Required, Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Display(Name = "Remarques")]
        public string? Remarques { get; set; }

        public ICollection<ApprovisionnementArticle> ApprovisionnementArticles { get; set; } = new List<ApprovisionnementArticle>();
    }
}
