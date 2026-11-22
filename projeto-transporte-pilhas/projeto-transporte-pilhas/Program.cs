using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_transporte_pilhas
{
    internal class Program
    {
        private const int CapacidadeVanInicial = 10;
        private static bool jornadaIniciada;
        private static int proximoIdViagem = 1;

        private static readonly Garagens garagens = new Garagens();
        private static readonly Veiculos veiculos = new Veiculos();
        private static readonly Viagens viagens = new Viagens();

        private static void Main(string[] args)
        {
            InicializarDados();

            int opcao;
            do
            {
                ExibirMenu();
                opcao = LerInteiro("Escolha uma opção: ");
                Console.WriteLine();

                try
                {
                    ExecutarOpcao(opcao);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro: " + ex.Message);
                }

                if (opcao != 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Pressione ENTER para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
            } while (opcao != 0);
        }

        private static void InicializarDados()
        {
            garagens.CadastrarGaragem(new Garagem(1, "Guarulhos"));
            garagens.CadastrarGaragem(new Garagem(2, "Congonhas"));

            for (int id = 1; id <= 8; id++)
            {
                veiculos.CadastrarVeiculo(new Veiculo(id, CapacidadeVanInicial));
            }
        }

        private static void ExibirMenu()
        {
            Console.WriteLine("=== TRANSPORTE DE PASSAGEIROS ===");
            Console.WriteLine("Jornada: " + (jornadaIniciada ? "INICIADA" : "ENCERRADA"));
            Console.WriteLine();
            Console.WriteLine("0. Encerrar programa");
            Console.WriteLine("1. Cadastrar veículo");
            Console.WriteLine("2. Cadastrar garagem");
            Console.WriteLine("3. Iniciar jornada");
            Console.WriteLine("4. Encerrar jornada");
            Console.WriteLine("5. Liberar viagem");
            Console.WriteLine("6. Listar veículos em uma garagem");
            Console.WriteLine("7. Informar quantidade de viagens por origem e destino");
            Console.WriteLine("8. Listar viagens por origem e destino");
            Console.WriteLine("9. Informar passageiros transportados por origem e destino");
            Console.WriteLine();
        }

        private static void ExecutarOpcao(int opcao)
        {
            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Programa encerrado.");
                    break;
                case 1:
                    CadastrarVeiculo();
                    break;
                case 2:
                    CadastrarGaragem();
                    break;
                case 3:
                    IniciarJornada();
                    break;
                case 4:
                    EncerrarJornada();
                    break;
                case 5:
                    LiberarViagem();
                    break;
                case 6:
                    ListarVeiculosDaGaragem();
                    break;
                case 7:
                    InformarQuantidadeViagens();
                    break;
                case 8:
                    ListarViagens();
                    break;
                case 9:
                    InformarPassageirosTransportados();
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }

        private static void CadastrarVeiculo()
        {
            ExigirJornadaEncerrada("cadastrar veículos");

            int id = veiculos.ProximoId();
            int capacidade = LerInteiro("Capacidade máxima de passageiros: ");
            var veiculo = new Veiculo(id, capacidade);
            veiculos.CadastrarVeiculo(veiculo);

            Console.WriteLine("Veículo cadastrado com o ID " + id + ".");
            Console.WriteLine("Ele será distribuído na próxima jornada.");
        }

        private static void CadastrarGaragem()
        {
            ExigirJornadaEncerrada("cadastrar garagens");

            string local = LerTexto("Local da garagem: ");
            var garagem = new Garagem(garagens.ProximoId(), local);
            garagens.CadastrarGaragem(garagem);

            Console.WriteLine("Garagem cadastrada com o ID " + garagem.Id + ".");
        }

        private static void IniciarJornada()
        {
            if (jornadaIniciada)
            {
                throw new InvalidOperationException("A jornada já está iniciada.");
            }

            List<Garagem> listaGaragens = garagens.Todas.ToList();
            if (listaGaragens.Count == 0)
            {
                throw new InvalidOperationException("É necessário ter ao menos uma garagem cadastrada.");
            }

            var frota = new List<Veiculo>();
            foreach (Garagem garagem in listaGaragens)
            {
                frota.AddRange(garagem.RetirarTodosOsVeiculos());
            }

            foreach (Veiculo veiculo in veiculos.Todos)
            {
                if (!frota.Any(item => item.Id == veiculo.Id))
                {
                    frota.Add(veiculo);
                }
            }

            for (int indice = 0; indice < frota.Count; indice++)
            {
                listaGaragens[indice % listaGaragens.Count].EmpilharVeiculo(frota[indice]);
            }

            jornadaIniciada = true;
            Console.WriteLine("Jornada iniciada.");
            Console.WriteLine("A frota foi distribuída alternadamente entre as garagens.");
        }

        private static void EncerrarJornada()
        {
            if (!jornadaIniciada)
            {
                throw new InvalidOperationException("A jornada já está encerrada.");
            }

            Console.WriteLine("=== RESUMO DA JORNADA ===");
            foreach (Veiculo veiculo in veiculos.Todos.OrderBy(item => item.Id))
            {
                int passageiros = viagens.Todas
                    .Where(viagem => viagem.IdVeiculo == veiculo.Id)
                    .Sum(viagem => viagem.QuantidadePassageiros);

                Console.WriteLine("Veículo {0}: {1} passageiro(s)", veiculo.Id, passageiros);
            }

            viagens.Limpar();
            jornadaIniciada = false;
            Console.WriteLine("Jornada encerrada. Os registros de viagens foram limpos.");
        }

        private static void LiberarViagem()
        {
            ExigirJornadaIniciada("liberar viagens");

            string origem = LerTexto("Origem: ");
            string destino = LerTexto("Destino: ");
            Garagem garagemOrigem = garagens.ObterPorLocal(origem);
            Garagem garagemDestino = garagens.ObterPorLocal(destino);

            if (garagemOrigem == null || garagemDestino == null)
            {
                throw new InvalidOperationException("A origem e o destino devem ser garagens cadastradas.");
            }

            if (garagemOrigem.Id == garagemDestino.Id)
            {
                throw new InvalidOperationException("A origem e o destino devem ser diferentes.");
            }

            Veiculo veiculo = garagemOrigem.ConsultarTopo();
            if (veiculo == null)
            {
                throw new InvalidOperationException("Não há veículos disponíveis na garagem de origem.");
            }

            int passageiros = LerInteiro("Quantidade de passageiros: ");
            if (passageiros <= 0 || passageiros > veiculo.MaximoPassageiros)
            {
                throw new InvalidOperationException(
                    "A quantidade deve ser positiva e menor ou igual à capacidade do veículo (" +
                    veiculo.MaximoPassageiros + ").");
            }

            garagemOrigem.DesempilharVeiculo();
            garagemDestino.EmpilharVeiculo(veiculo);
            viagens.CadastrarViagem(new Viagem(
                proximoIdViagem++, veiculo.Id, garagemOrigem.Local, garagemDestino.Local, passageiros));

            Console.WriteLine("Viagem liberada com o veículo " + veiculo.Id + ".");
        }

        private static void ListarVeiculosDaGaragem()
        {
            string local = LerTexto("Local da garagem: ");
            Garagem garagem = garagens.ObterPorLocal(local);
            if (garagem == null)
            {
                throw new InvalidOperationException("Garagem não encontrada.");
            }

            Console.WriteLine("Garagem: " + garagem.Local);
            Console.WriteLine("Quantidade de veículos: " + garagem.QtdeVeiculos);
            Console.WriteLine("Potencial total: " + garagem.PotencialDeTransporte());
            Console.WriteLine("Veículos no topo para a base:");

            foreach (Veiculo veiculo in garagem.Veiculos)
            {
                Console.WriteLine("- ID {0}: {1} passageiro(s)", veiculo.Id, veiculo.MaximoPassageiros);
            }
        }

        private static void InformarQuantidadeViagens()
        {
            string origem;
            string destino;
            LerOrigemEDestino(out origem, out destino);
            Console.WriteLine("Quantidade de viagens: " + viagens.Quantidade(origem, destino));
        }

        private static void ListarViagens()
        {
            string origem;
            string destino;
            LerOrigemEDestino(out origem, out destino);
            IEnumerable<Viagem> resultado = viagens.Filtrar(origem, destino).ToList();

            if (!resultado.Any())
            {
                Console.WriteLine("Nenhuma viagem encontrada.");
                return;
            }

            foreach (Viagem viagem in resultado)
            {
                Console.WriteLine("Viagem {0}: veículo {1}, {2} -> {3}",
                    viagem.Id, viagem.IdVeiculo, viagem.Origem, viagem.Destino);
            }
        }

        private static void InformarPassageirosTransportados()
        {
            string origem;
            string destino;
            LerOrigemEDestino(out origem, out destino);
            Console.WriteLine("Passageiros transportados: " + viagens.TotalPassageiros(origem, destino));
        }

        private static void LerOrigemEDestino(out string origem, out string destino)
        {
            origem = LerTexto("Origem: ");
            destino = LerTexto("Destino: ");
        }

        private static int LerInteiro(string mensagem)
        {
            int valor;
            while (true)
            {
                Console.Write(mensagem);
                if (int.TryParse(Console.ReadLine(), out valor))
                {
                    return valor;
                }

                Console.WriteLine("Informe um número inteiro válido.");
            }
        }

        private static string LerTexto(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string valor = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(valor))
                {
                    return valor.Trim();
                }

                Console.WriteLine("O valor não pode ficar vazio.");
            }
        }

        private static void ExigirJornadaIniciada(string operacao)
        {
            if (!jornadaIniciada)
            {
                throw new InvalidOperationException("Não é possível " + operacao + " com a jornada encerrada.");
            }
        }

        private static void ExigirJornadaEncerrada(string operacao)
        {
            if (jornadaIniciada)
            {
                throw new InvalidOperationException("Não é possível " + operacao + " com a jornada iniciada.");
            }
        }
    }
}
