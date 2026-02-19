
class InformacaoTecnica
{
    public InformacaoTecnica(decimal tamanho, string sistemaOperacional)
    {
        Tamanho = tamanho;
        SistemaOperacional = sistemaOperacional;
    }

    public decimal Tamanho { get; set; }
    public string SistemaOperacional{ get; set; }
}