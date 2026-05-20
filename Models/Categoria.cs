using System.Text.Json.Serialization;

namespace MinhaApiComSQLite.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nome { get; set; } = String.Empty;

        [JsonIgnore]
        public ICollection<Produto> Produtos { get; set; }
            = new List<Produto>();
    }
}
