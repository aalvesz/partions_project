namespace Partial_05.Models;

public class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public bool Disponivel { get; set; }
    public DateTime DataCadastro { get; set; }
}