using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CacauShowApi.Models
{
    public class LoteProducao
    {
        public int Id { get; set; }
        public required string CodigoLote { get; set; }
        public DateTime DataFrabricacao { get; set; }
        public int ProdutoId { get; set; }
        public required string Status { get; set; }
    }
}