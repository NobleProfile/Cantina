namespace Loja.C01.Domain;

public class CategoriaModel
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;

    public ICollection<ProdutoModel> produtos { get; set; } = [];
}