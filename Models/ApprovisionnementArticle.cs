using System.ComponentModel.DataAnnotations;

namespace GES_APPRO.Models
{
    public class ApprovisionnementArticle
    {
        public int Id { get; set; }

        public int ApprovisionnementId { get; set; }
        public Approvisionnement Approvisionnement { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }

        [Required]
        public int Quantite { get; set; }

        [DataType(DataType.Currency)]
        public decimal Prix { get; set; }
    }
}
