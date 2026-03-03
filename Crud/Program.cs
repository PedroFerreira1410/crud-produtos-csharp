using System;

namespace Crud
{
    //Representa um produto do sistema
    //O Id é gerado automaticamente no momento do cadastro
    internal class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }
}

