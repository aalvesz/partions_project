using Microsoft.AspNetCore.Mvc;
using Partial_05.Models;


namespace Partial_05.Controllers;

public class LivroController : Controller
{
    private List<Livro> ObterLivros()
    {
        return new List<Livro>()
        {
            new Livro
            {
                Id = 1,
                Titulo = "Anne em Avonlea",
                Autor = "Lucy M.",
                Ano = 2014,
                Disponivel = true,
                DataCadastro = DateTime.Now,
            }, 
            new Livro
            {
            Id = 2,
            Titulo = "1984",
            Autor = "George Orwell",
            Ano = 1949,
            Disponivel = true,
            DataCadastro = DateTime.Now
            },
            new Livro
            {
            Id = 3,
            Titulo = "Verity",
            Autor = "Colleen Hoover",
            Ano = 2018,
            Disponivel = false,
            DataCadastro = DateTime.Now
        },
            new Livro
            {
                Id = 4,
                Titulo = "É assim que acaba",
                Autor = "Colleen Hoover",
                Ano = 2016,
                Disponivel = true,
                DataCadastro = DateTime.Now
            },
            
            new Livro
            {
            Id = 5,
            Titulo = "Pequeno Principe",
            Autor = "Antoine de Saint-Exupéry\n",
            Ano = 1943,
            Disponivel = false,
            DataCadastro = DateTime.Now
        }
        };
    }

    private List<LivroViewModel> ObterTodosLivros()
    {
        var livros = ObterLivros();
        return livros.Select(l => LivroViewModel.FromLivro(l)).ToList();
    }

    private List<LivroViewModel> ObterLivrosFavoritos()
    {
        var livros = ObterLivros().Where(l => l.Id is 1 or 2 or 5);
        return livros.Select(l => LivroViewModel.FromLivro(l)).ToList();
    }
    
    // GET
    public IActionResult Index()
    {
        var livros = ObterTodosLivros();
        return View(livros);
    }
    public IActionResult Favoritos()
    {
        var livros = ObterLivrosFavoritos();
        return View(livros);
    }
}