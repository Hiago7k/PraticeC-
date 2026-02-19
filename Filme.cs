class Filme
{
    public Filme(string titulo, int classificacaoEtaria)
    {
        Titulo = titulo;
        ClassificacaoEtaria = classificacaoEtaria;
    }

    public string Titulo { get; set; }
    public int ClassificacaoEtaria { get; set; }



    public bool PodeAssistir(int idadeUsuario)
    {
        return idadeUsuario >= ClassificacaoEtaria; 
    }

    public void ExibirResultado(int idadeUsuario)
    {
        if (idadeUsuario >= ClassificacaoEtaria)
        {
            Console.WriteLine($"Usuario com {idadeUsuario} Pode assitir");
        }
        else
        {
            Console.WriteLine($" Usuario com {idadeUsuario} Nao pode assitir");
        }
    }
}
