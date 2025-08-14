using exemploPOO.Models;

ContaCorrente c1 = new ContaCorrente(12345, 1000.00m);
c1.Sacar(200.00m);

c1.ExibirSaldo();
c1.Sacar(500.00m);
c1.ExibirSaldo();


// Pessoa p1 = new Pessoa();
// p1.Nome = "João";   
// p1.Idade = 30;
// p1.Apresentar();
