using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Cliente cliente1 = new Cliente(1,"Marney","111.111.111/60","marney@email.com","Madruga");
        Cliente cliente2 = new Cliente(2,"Marnei","222.111.111/60","marnei@email.com","Bidu");
        Cliente cliente3 = new Cliente(3,"Marley","333.111.111/60","marley@email.com","stive");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);

        ViewBag.listaClientes = listaClientes;

        Fornecedor fornecedor1 = new Fornecedor(1,"SENAI PET","111.555.111/0001","senaipet@gmail.com");
        Fornecedor fornecedor2 = new Fornecedor(2,"SENAY PET","222.555.111/0001","senaypet@gmail.com");

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);

        ViewBag.listaFornecedores = listaFornecedores;





        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
