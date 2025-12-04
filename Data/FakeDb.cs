using GestionApprovisionnement.Models;
using System;
using System.Collections.Generic;

namespace GestionApprovisionnement.Data
{
    public class FakeDb
    {
        public List<Fournisseur> Fournisseurs { get; set; }
        public List<Article> Articles { get; set; }
        public List<Approvisionnement> Approvisionnements { get; set; }
        public List<ApprovisionnementArticle> ApprovisionnementArticles { get; set; }

        public FakeDb()
        {
            Fournisseurs = new List<Fournisseur>
            {
                new Fournisseur { Id = 1, Nom = "Textiles Dakar SARL", Telephone = "33 123 45 67", Email = "contact@textilesdakar.sn", Adresse = "Dakar, Plateau" },
                new Fournisseur { Id = 2, Nom = "Mercerie Centrale", Telephone = "33 987 65 43", Email = "info@mercerie.sn", Adresse = "Dakar, Médina" },
                new Fournisseur { Id = 3, Nom = "Tissus Premium", Telephone = "33 456 78 90", Email = "vente@tissuspremium.sn", Adresse = "Thiès, Centre" }
            };

            Articles = new List<Article>
            {
                new Article { Id = 1, Reference = "TIS-001", Designation = "Tissu Coton", PrixUnitaire = 15000, StockActuel = 100 },
                new Article { Id = 2, Reference = "BOU-002", Designation = "Boutons Dorés", PrixUnitaire = 500, StockActuel = 200 },
                new Article { Id = 3, Reference = "FIL-003", Designation = "Fil Polyester", PrixUnitaire = 1200, StockActuel = 150 },
                new Article { Id = 4, Reference = "FER-004", Designation = "Fermeture Éclair", PrixUnitaire = 800, StockActuel = 80 }
            };

            Approvisionnements = new List<Approvisionnement>
            {
                new Approvisionnement
                {
                    Id = 1,
                    Reference = "APP-2023-001",
                    DateApprovisionnement = new DateTime(2023, 4, 15),
                    FournisseurId = 1,
                    MontantTotal = 750000,
                    Statut = "Validé",
                    Observations = ""
                },
                new Approvisionnement
                {
                    Id = 2,
                    Reference = "APP-2023-002",
                    DateApprovisionnement = new DateTime(2023, 4, 10),
                    FournisseurId = 2,
                    MontantTotal = 320000,
                    Statut = "Validé",
                    Observations = ""
                },
                new Approvisionnement
                {
                    Id = 3,
                    Reference = "APP-2023-003",
                    DateApprovisionnement = new DateTime(2023, 4, 5),
                    FournisseurId = 3,
                    MontantTotal = 450000,
                    Statut = "Validé",
                    Observations = ""
                }
            };

            ApprovisionnementArticles = new List<ApprovisionnementArticle>
            {
                new ApprovisionnementArticle { Id = 1, ApprovisionnementId = 1, ArticleId = 1, Quantite = 50, PrixUnitaire = 15000 },
                new ApprovisionnementArticle { Id = 2, ApprovisionnementId = 2, ArticleId = 2, Quantite = 100, PrixUnitaire = 500 }
            };
        }
    }
}