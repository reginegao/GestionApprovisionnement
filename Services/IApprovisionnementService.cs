using GestionApprovisionnement.Models;
using System;
using System.Collections.Generic;

namespace GestionApprovisionnement.Services
{
    public interface IApprovisionnementService
    {
        List<Fournisseur> GetFournisseurs();
        List<Article> GetArticles();
        List<Approvisionnement> GetApprovisionnements();
        Approvisionnement? GetApprovisionnementById(int id);
        void CreateApprovisionnement(Approvisionnement approvisionnement, List<ApprovisionnementArticleVM> articles);
        List<Approvisionnement> FilterApprovisionnements(DateTime? startDate, DateTime? endDate, int? fournisseurId);
        decimal GetTotalAmount();
    }
}