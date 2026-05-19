namespace ATIVIDADEP2.Models
{
    public class Produto : Base
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
    }
}