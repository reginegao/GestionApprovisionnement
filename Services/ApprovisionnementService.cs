using GestionApprovisionnement.Data;
using GestionApprovisionnement.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionApprovisionnement.Services
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private readonly FakeDb _db;

        public ApprovisionnementService(FakeDb db)
        {
            _db = db;
        }

        public List<Fournisseur> GetFournisseurs()
        {
            return _db.Fournisseurs.OrderBy(f => f.Nom).ToList();
        }

        public List<Article> GetArticles()
        {
            return _db.Articles.OrderBy(a => a.Designation).ToList();
        }

        public List<Approvisionnement> GetApprovisionnements()
        {
            var appros = _db.Approvisionnements.Select(a => new Approvisionnement
            {
                Id = a.Id,
                Reference = a.Reference,
                DateApprovisionnement = a.DateApprovisionnement,
                FournisseurId = a.FournisseurId,
                Fournisseur = _db.Fournisseurs.FirstOrDefault(f => f.Id == a.FournisseurId),
                MontantTotal = a.MontantTotal,
                Statut = a.Statut,
                Observations = a.Observations
            }).ToList();

            return appros.OrderByDescending(a => a.DateApprovisionnement).ToList();
        }

        public Approvisionnement? GetApprovisionnementById(int id)
        {
            var appro = _db.Approvisionnements.FirstOrDefault(a => a.Id == id);
            if (appro != null)
            {
                appro.Fournisseur = GetFournisseurById(appro.FournisseurId);
                appro.Lignes = _db.ApprovisionnementArticles
                    .Where(la => la.ApprovisionnementId == id)
                    .Select(la => new ApprovisionnementArticle
                    {
                        Id = la.Id,
                        ArticleId = la.ArticleId,
                        Article = GetArticleById(la.ArticleId),
                        Quantite = la.Quantite,
                        PrixUnitaire = la.PrixUnitaire
                    }).ToList();
            }
            return appro;
        }

        public void CreateApprovisionnement(Approvisionnement appro, List<ApprovisionnementArticleVM> articlesVM)
        {
            var annee = DateTime.Now.Year;
            var numero = _db.Approvisionnements.Count(a => a.DateApprovisionnement.Year == annee) + 1;
            appro.Reference = $"APP-{annee}-{numero:D3}";

            var articles = new List<ApprovisionnementArticle>();
            decimal total = 0;

            foreach (var item in articlesVM)
            {
                var article = new ApprovisionnementArticle
                {
                    ArticleId = item.ArticleId,
                    Quantite = item.Quantite,
                    PrixUnitaire = item.PrixUnitaire
                };
                articles.Add(article);
                total += article.MontantLigne;

                var stockArticle = GetArticleById(item.ArticleId);
                if (stockArticle != null)
                {
                    stockArticle.StockActuel += item.Quantite;
                }
            }

            appro.MontantTotal = total;
            appro.Id = _db.Approvisionnements.Count + 1;
            _db.Approvisionnements.Add(appro);

            foreach (var article in articles)
            {
                article.Id = _db.ApprovisionnementArticles.Count + 1;
                article.ApprovisionnementId = appro.Id;
                _db.ApprovisionnementArticles.Add(article);
            }
        }

        public List<Approvisionnement> FilterApprovisionnements(DateTime? startDate, DateTime? endDate, int? fournisseurId)
        {
            var appros = GetApprovisionnements();

            if (startDate.HasValue)
                appros = appros.Where(a => a.DateApprovisionnement >= startDate.Value).ToList();

            if (endDate.HasValue)
                appros = appros.Where(a => a.DateApprovisionnement <= endDate.Value).ToList();

            if (fournisseurId.HasValue)
                appros = appros.Where(a => a.FournisseurId == fournisseurId.Value).ToList();

            return appros;
        }

        public decimal GetTotalAmount()
        {
            return _db.Approvisionnements.Sum(a => a.MontantTotal);
        }

        private Fournisseur? GetFournisseurById(int id)
        {
            return _db.Fournisseurs.FirstOrDefault(f => f.Id == id);
        }

        private Article? GetArticleById(int id)
        {
            return _db.Articles.FirstOrDefault(a => a.Id == id);
        }
    }
}