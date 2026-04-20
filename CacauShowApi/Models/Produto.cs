using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CacauShowApi.Models
{
    public class Produto
    {
        public int id { get; set; }
        public required string Nome { get; set; }
        public required string Tipo { get; set; }
        public decimal PrecoBase { get; set; }
    }
}