using System;
using System.Collections.Generic;

namespace GestionApprovisionnement.Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime DateApprovisionnement { get; set; } = DateTime.Now;
        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }
        public List<ApprovisionnementArticle> Lignes { get; set; } = new List<ApprovisionnementArticle>();
        public decimal MontantTotal { get; set; }
        public string Statut { get; set; } = "En attente";
        public string Observations { get; set; } = string.Empty;
    }
}