using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CacauShowApi.Data;
using CacauShowApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CacauShowApi.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PedidoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Pedidos.ToList());
        }

        [HttpPost]
        public IActionResult Post(Pedido pedido)
        {
            var franquia = _context.Franquias.Find(pedido.UnidadeId);

            if(franquia == null)
            {
                return BadRequest("Franquia não encontrada. ");
            }
            
            var totalItens = _context.Pedidos.Where(p => p.UnidadeId == pedido.UnidadeId).Sum(p => p.Quantidade);

            if (totalItens + pedido.Quantidade>franquia.CapacidadeEstoque)
            {
                return BadRequest("Capacidade logística da loja excedida. Não é possível receber mais produtos.");
            }

            var produto = _context.Produtos.Find(pedido.ProdutoId);

            if (produto == null)
            {
                return BadRequest("Produto não encontrado.");
            }
            
            pedido.ValorTotal = (int)(produto.PrecoBase * pedido.Quantidade);

            if (produto.Tipo == "Sazonal")
            {
                pedido.ValorTotal += 15;

                Console.WriteLine("Produto sazonal detectad: Adicionando embalagem de presente premium!");

            }

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            return Ok(pedido);
        }
    }
}