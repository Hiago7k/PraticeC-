class Retangulo
{
 
    public decimal Altura { get; set; }
    public decimal largura { get; set; }


    public void CalcularArea()
    {
        var area =  Altura * largura;
        Console.WriteLine($"Area do retangulo = {area} ");
    }
}