using System;
using System.Collections.Generic;
using System.Text;

namespace Crud
{
    internal class Program
    {
        static List<Produto> produtos = new List<Produto>(); //Criação da lista estática que simula um banco de dados em memória

        //Função de busca um produto pelo Id dentro da lista
        //Retorna null se o produto não existir
        static Produto buscarID(int idInformado) 
        {
            foreach(Produto produto in produtos)
            {
                if (produto.Id == idInformado)
                    return produto;
            }
            return null;
        }

        //Constantes utilizadas para o menu
        const int cadastrarProduto = 1;
        const int listarProdutos = 2;
        const int atualizarProduto = 3;
        const int removerProduto = 4;
        const int deletarConta = 5;
        const int Sair = 0;

        static void Main()
        {
            int idInformado;
            //Controle manual para geração de Id's únicos 
            int proximoId = 1;
            int opcao;
            do
            {
                //Menu
                Console.WriteLine("--Central de Produtos--");
                Console.WriteLine("Escolha uma opção: ");
                Console.WriteLine($"{cadastrarProduto} - Cadastrar Produto");
                Console.WriteLine($"{listarProdutos} - Listar Produtos");
                Console.WriteLine($"{atualizarProduto} - Atualizar Produtos");
                Console.WriteLine($"{removerProduto} - Remover Produto");
                Console.WriteLine($"{Sair} - Sair");
                Console.WriteLine("");
                Console.Write("Opção: ");
                opcao = int.Parse(Console.ReadLine());

                switch( opcao )
                {
                    //Cadastro de produto
                    case cadastrarProduto:
                        Console.WriteLine("");
                        Console.Write("Informe o nome do produto: ");
                        string nomeInformado= Console.ReadLine();

                        Console.WriteLine("");
                        Console.Write("Informe o preço unitário do produto: ");
                        decimal precoInformado = decimal.Parse(Console.ReadLine());

                        Console.WriteLine("");
                        Console.Write("Informe a quantidade em estoque: ");
                        int estoqueInformado = int.Parse(Console.ReadLine());

                        Produto novoProduto = new Produto();
                        //Atribui um ID único ao produto (simulando auto-incremento)
                        novoProduto.Id = proximoId;
                        proximoId++;

                        novoProduto.Nome = nomeInformado;
                        novoProduto.Preco = precoInformado;
                        novoProduto.Estoque = estoqueInformado;

                        produtos.Add(novoProduto);

                        Console.WriteLine("Produto cadastrado com sucesso!");
                        Console.WriteLine($"Id: {novoProduto.Id}");
                        Console.WriteLine("");
                    break;

                    //Listagem de produto
                    case listarProdutos:
                        {
                            if (produtos.Count == 0)
                            {
                                Console.WriteLine("Nenhum produto encontrado.");
                                break;
                            }

                            foreach (Produto produto in produtos)
                            {
                                Console.WriteLine($"Produto: {produto.Nome}");
                                Console.WriteLine($"Preço unitário: {produto.Preco}");
                                Console.WriteLine($"Quantidade em estoque: {produto.Estoque}");
                                Console.WriteLine($"Id: {produto.Id}");
                                Console.WriteLine("--------------------------");
                                Console.WriteLine("");
                            }
                            break;
                        }

                    //Alterações nos produtos
                    case atualizarProduto:
                        {
                            Console.Write("Informe o id do seu produto: ");
                            idInformado = int.Parse(Console.ReadLine());

                            Produto produtoListado = buscarID(idInformado);
                            if (produtoListado == null)
                            {
                                Console.WriteLine("Produto não encontrado.");
                            }
                            else
                            {
                                Console.WriteLine("Produto encontrado. O que deseja alterar?");
                                Console.WriteLine("1 - Nome");
                                Console.WriteLine("2 - Preço");
                                Console.WriteLine("3 - Quantidade em estoque");
                                Console.Write("Opção: ");
                                int alteracao = int.Parse(Console.ReadLine());
                                switch(alteracao)
                                {
                                    case 1:
                                        Console.Write("Novo nome: ");
                                        produtoListado.Nome = Console.ReadLine();
                                    break;

                                    case 2:
                                        Console.Write("Novo preço: ");
                                        produtoListado.Preco = decimal.Parse(Console.ReadLine());
                                        break;

                                    case 3:
                                        Console.Write("Nova quantidade em estoque: ");
                                        produtoListado.Estoque = int.Parse(Console.ReadLine());
                                        break;

                                    default:
                                        Console.WriteLine("Opção inválida.");
                                    break;
                                }
                                Console.WriteLine("Produto atualizado com sucesso.");
                            }
                            break;
                        }

                    //Deletar produtos
                    case removerProduto:
                        Console.Write("Informe o id do seu produto: ");
                        idInformado = int.Parse(Console.ReadLine());

                        Produto produtoEncontrado = buscarID(idInformado);
                        if(produtoEncontrado == null)
                        {
                            Console.WriteLine("Produto não encontrado.");
                        }
                        else
                        {
                            Console.WriteLine("Produto encontrado.");
                            Console.WriteLine("Deseja deletar esse produto? (S/N): ");
                            string resposta = Console.ReadLine();

                            if(resposta == "s" ||  resposta == "S")
                            {
                                produtos.Remove(produtoEncontrado);
                                Console.WriteLine("Produto removido.");
                            }
                            else
                            {
                                Console.WriteLine("Operação inválida.");
                            }
                        }
                    break;

                    case Sair:
                        Console.WriteLine("Saindo...");
                    break;

                    default:
                        Console.WriteLine("Opção Inválida.");
                    break;
                }
            } while (opcao != Sair);
        }
    }
}
