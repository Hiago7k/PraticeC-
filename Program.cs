//Livro livro = new Livro();
//livro.Titulo = "Dom Casmurro";
//livro.Autor = "Machado de Assis";

//Console.WriteLine($"Livro {livro.Titulo}");
//Console.WriteLine($"Autor {livro.Autor}");

//Passagem passagem = new Passagem("Lucas Suuza", "Paris");
//Console.WriteLine($"Passageiro {passagem.Passageiro}");
//Console.WriteLine($"Destino {passagem.Destino}");

//ContaBancaria minhaconta = new ContaBancaria("78901-2", 1000.00);
//Console.WriteLine(minhaconta.Saldo);
//Console.WriteLine(minhaconta.NumeroConta);
//minhaconta.Depositar(500.00);
//Console.WriteLine();
//Console.WriteLine(minhaconta.Saldo);

//Funcionario funcionario = new Funcionario("Carlos Pereira", "Ässistente de Negocios");
//funcionario.Promover("Desenvolvedor Junior");

//Console.WriteLine($"Funcionario {funcionario.Nome}");
//Console.WriteLine($"Funcionario {funcionario.Cargo}");

//Retangulo retangulo = new Retangulo();
//retangulo.Altura = 10;
//retangulo.largura = 10;

//retangulo.CalcularArea();
//Filme filme = new Filme("Matrix", 16);
//filme.ExibirResultado(14);
//filme.ExibirResultado(20);

//Produto produto = new Produto("Caneta Azul", 20);
//produto.Retirar(5);
//produto.ExibirEstoque();
//produto.Retirar(30);

//Pedido pedido = new Pedido("001", "Ana Silva", "Pendente");
//pedido.ExibirPedido();
//pedido.AtualizarStatus("Enviado");
//Console.WriteLine();
//pedido.ExibirPedido();

//Consulta consulta = new Consulta("Joao Lima", "Dra. Renata", new DateTime(2025, 5, 20));
//consulta.ExibirResumo();
//consulta.Reagendar(new DateTime(2026, 2, 18));
//Console.WriteLine();
//consulta.ExibirResumo();

InformacaoTecnica info  = new InformacaoTecnica(1500, "Windows/Mac");
ProdutoDigital produto = new ProdutoDigital("Photoshop", 89.99, info);
produto.ExibirDetalhes();
