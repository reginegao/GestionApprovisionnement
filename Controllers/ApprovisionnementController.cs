using GestionApprovisionnement.Models;
using GestionApprovisionnement.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionApprovisionnement.Controllers
{
    public class ApprovisionnementController : Controller
    {
        private readonly IApprovisionnementService _service;
        private const int PageSize = 10;

        public ApprovisionnementController(IApprovisionnementService service)
        {
            _service = service;
        }

        public IActionResult Index(string search, int? fournisseurId, 
                                  DateTime? dateDebut, DateTime? endDate, int page = 1)
        {
            var allAppros = _service.GetApprovisionnements();
            
            var filteredAppros = allAppros;
            
            if (!string.IsNullOrEmpty(search))
            {
                filteredAppros = filteredAppros
                    .Where(a => a.Reference.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                               a.Fournisseur?.Nom.Contains(search, StringComparison.OrdinalIgnoreCase) == true)
                    .ToList();
            }
            
            if (fournisseurId.HasValue)
            {
                filteredAppros = filteredAppros
                    .Where(a => a.FournisseurId == fournisseurId.Value)
                    .ToList();
            }
            
            if (dateDebut.HasValue)
            {
                filteredAppros = filteredAppros
                    .Where(a => a.DateApprovisionnement >= dateDebut.Value)
                    .ToList();
            }
            
            if (endDate.HasValue)
            {
                filteredAppros = filteredAppros
                    .Where(a => a.DateApprovisionnement <= endDate.Value)
                    .ToList();
            }
            
            var totalItems = filteredAppros.Count;
            var totalPages = (int)Math.Ceiling((double)totalItems / PageSize);
            
            var pagedAppros = filteredAppros
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();
            
            ViewBag.Fournisseurs = _service.GetFournisseurs();
            ViewBag.Search = search;
            ViewBag.FournisseurId = fournisseurId;
            ViewBag.DateDebut = dateDebut;
            ViewBag.DateFin = endDate;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            
            return View(pagedAppros);
        }

        public IActionResult Create()
        {
            ViewBag.Fournisseurs = _service.GetFournisseurs();
            ViewBag.Articles = _service.GetArticles();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Approvisionnement approvisionnement, 
                                   [FromForm] List<ApprovisionnementArticleVM> articles)
        {
            if (ModelState.IsValid && articles != null && articles.Any())
            {
                _service.CreateApprovisionnement(approvisionnement, articles);
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.Fournisseurs = _service.GetFournisseurs();
            ViewBag.Articles = _service.GetArticles();
            return View(approvisionnement);
        }

        public IActionResult Details(int id)
        {
            var approvisionnement = _service.GetApprovisionnementById(id);
            if (approvisionnement == null)
            {
                return NotFound();
            }
            
            return View(approvisionnement);
        }

        public IActionResult Filter()
        {
            ViewBag.Fournisseurs = _service.GetFournisseurs();
            return View();
        }

        [HttpPost]
        public IActionResult Filter(DateTime? startDate, DateTime? endDate, int? fournisseurId)
        {
            var results = _service.FilterApprovisionnements(startDate, endDate, fournisseurId);
            ViewBag.Fournisseurs = _service.GetFournisseurs();
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.FournisseurId = fournisseurId;
            return View("FilterResults", results);
        }
    }
}