using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CacauShowApi.Models
{
    public class Franquia
    {
        public int id { get; set; }
        public required string NomeLoja { get; set; }
        public required string Cidade { get; set; }
        public int CapacidadeEstoque { get; set; }
    }
}