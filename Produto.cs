class Produto
{
    public Produto(string nome, int qunatidadeEstoque)
    {
        Nome = nome;
        this.qunatidadeEstoque = qunatidadeEstoque;
    }

    public string Nome { get; set; }
    private int qunatidadeEstoque { get; set; }

    public void Retirar(int quantidade)
    {
        if (quantidade <= qunatidadeEstoque)
        {
            qunatidadeEstoque -= quantidade;
            Console.WriteLine($"Retirada de {quantidade} realizada com sucesso.");
        }
        else
        {
            Console.WriteLine($"Erro: estoque insuficiente para retirada de {quantidade} unidades.");
        }
    }


    public void ExibirEstoque()
    {
        Console.WriteLine($"Estoque: {qunatidadeEstoque}");
    }
}