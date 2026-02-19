using System.Data;

class Consulta
{
    public Consulta(string nomePaciente, string nomeMedico, DateTime dataConsulta)
    {
        NomePaciente = nomePaciente;
        NomeMedico = nomeMedico;
        DataConsulta = dataConsulta;
    }

    public string NomePaciente { get; set; }
    public string NomeMedico { get; set; }
    public DateTime DataConsulta { get; set; }

    public void Reagendar(DateTime novaData)
    {
        DataConsulta = novaData;
    }

    public void ExibirResumo()
    {
        if (DataConsulta != DataConsulta)
        {
            Console.WriteLine($"Consulta marcada com {NomeMedico} para o paciente {NomePaciente}");
            Console.WriteLine($"Data {DataConsulta}");
        }
        else 
        {
            Console.WriteLine($"Consulta marcada com {NomeMedico} para o paciente {NomePaciente}");
            Console.WriteLine($"Data {DataConsulta}");
        }
    }


}
