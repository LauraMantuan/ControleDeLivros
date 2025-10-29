using ControleDeLivros.Data;
using ControleDeLivros.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;

namespace ControleDeLivros.Controllers
{
    public class CategoriaController : Controller
    {

        private readonly AppDbContext _context;
        public CategoriaController(AppDbContext context)
        {
            _context = context;

        }

        public IActionResult Index()
        {
            var categorias = _context.Categorias.ToList();
            return View(categorias);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Add(categoria);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoria);
        }
        public IActionResult Edit(int id)
        {
            var categoria= _context.Categorias.Find(id);
            return View(categoria);
        }

        [HttpPost]
        public IActionResult Edit(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var livro = _context.Categorias.Find(id);
            _context.Categorias.Remove(livro);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
