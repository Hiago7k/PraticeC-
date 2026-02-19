class Funcionario
{
    public Funcionario(string nome, string cargo)
    {
        Nome = nome;
        Cargo = cargo;
    }

    public string Nome { get; set; }
    public string Cargo { get; set; }


    public void Promover(string novoCargo)
    {
        if (Cargo ==  novoCargo)
        {
            Console.WriteLine("Erro: o novo cargo deve ser diferente do atual!");
        }
        else 
        {
            Console.WriteLine("Promocao realizada com sucesso!");
        }
    }
}