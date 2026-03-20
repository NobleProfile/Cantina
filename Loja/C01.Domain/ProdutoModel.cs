using System.ComponentModel.DataAnnotations.Schema;

namespace Loja.C01.Domain;

public class ProdutoModel
{
    [Column ("id")]
    public int Id { get; set; }

    [Column("nome")]
    public string Descricao { get; set; } = string.Empty;

    [Column("preco")]
    public decimal Preco { get; set; }

    [Column("qtd")]
    public int Quantidade { get; set; }

    [Column("id_categoria")]
        public int CategoriaId { get; set; }
        public CategoriaModel? Categoria { get; set; } = null!;
    }
