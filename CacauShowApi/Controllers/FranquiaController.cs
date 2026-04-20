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
    public class FranquiaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FranquiaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Franquias.ToList());
        }

        [HttpPost]
        public IActionResult Post (Franquia franquia)
        {
            _context.Franquias.Add(franquia);
            _context.SaveChanges();

            return Ok(franquia);
        }
    }
}