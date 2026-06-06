using Microsoft.AspNetCore.Mvc;
using Cadastro_Aluno.Models;

namespace Cadastro_Aluno.Controllers
{
    public class AlunoController : Controller
    {
        [HttpGet] 
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar (Aluno aluno)
        {

            if (ModelState.IsValid) 
            {
            ViewBag.Sucesso = $"Aluno {aluno.Nome} cadastrado com sucesso!";
            return View(new Aluno());
            }

            return View(aluno);
        }
    }
}