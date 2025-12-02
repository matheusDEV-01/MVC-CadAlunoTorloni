using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CadAlunoTorloni.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CadAlunoTorloni.Controllers
{
   
    public class FrutasController : Controller
    {
        private readonly ILogger<FrutasController> _logger;

        public FrutasController(ILogger<FrutasController> logger)
        {
            _logger = logger;
        }

// Criar uma lista de frutas
private List<Fruta> frutas = new List<Fruta>
{
    new Fruta{Id = 1, Nome = "Maçã", Cor = "Vermelha", Categoria = "Tropical"},
    new Fruta{Id = 2, Nome = "Banana", Cor = "Amarela", Categoria = "Tropical"},
    new Fruta{Id = 3, Nome = "Uva", Cor = "Roxa", Categoria = "Tropical"},
    new Fruta{Id = 4, Nome = "Limão", Cor = "Verde", Categoria = "Citricas"},
    new Fruta{Id = 5, Nome = "Abacaxi", Cor = "Amarela", Categoria = "Citricas"},
};


        public IActionResult Index()
        {
            return View(frutas);
        }

          public IActionResult FrutasCitricas()
    {
        return View();
    }
          public IActionResult FrutasTropicais()
    {
        return View();
    }
          public IActionResult Create()
    {
        return View();
    }

//Método para salvar uma fruta
[HttpPost]
          public IActionResult Create(Fruta fruta)
    {
        //salvar no array
        fruta.Id = frutas.Max(f => f.Id) + 1;
        frutas.Add(fruta);
        //redirecionar o  usuário para o Index
        return RedirectToAction("Index");
    }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}