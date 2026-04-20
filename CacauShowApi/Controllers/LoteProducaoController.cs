using CacauShowApi.Data;
using CacauShowApi.Models;
using Microsoft.AspNetCore.Mvc;


namespace CacauShowApi.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class LoteProducaoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoteProducaoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.LoteProducaos.ToList());
        }

        [HttpPost]
        public IActionResult Post(LoteProducao lote)
        {
            var produto = _context.Produtos.Find(lote.ProdutoId);

            if (produto == null)
                return BadRequest("Produto não existe.");

            if (lote.DataFrabricacao > DateTime.Now)
                return Conflict("Lote inválido: Data de fabricação não pode ser maior que a data atual. ");

            _context.LoteProducaos.Add(lote);
            _context.SaveChanges();

            return Ok(lote);
        }

    }
}