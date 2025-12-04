namespace GestionApprovisionnement.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public decimal PrixUnitaire { get; set; }
        public int StockActuel { get; set; }
    }
}