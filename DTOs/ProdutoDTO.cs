namespace MinhaApiComSQLite.DTOs
{
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int CategoriaId { get; set; }
        public CategoriaDTO? Categoria { get; set; }
        public int Quantidade { get; set; }
    }
}
