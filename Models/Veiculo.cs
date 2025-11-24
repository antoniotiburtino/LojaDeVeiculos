using System.ComponentModel.DataAnnotations.Schema;

namespace LojaDeVeiculos.Models
{
    public class Veiculo
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Cor { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Preco { get; set; }


    }
}
