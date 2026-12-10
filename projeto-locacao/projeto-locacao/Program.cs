using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace projeto_locacao
{
    internal class Program
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            

            Locadora locadora = new Locadora();
            int opcao;

            do
            {
                ExibirMenu();
                opcao = LerInteiro("Escolha uma opção: ", 0, 8);
                Console.WriteLine();

                try
                {
                    switch (opcao)
                    {
                        case 1:
                            CadastrarTipoEquipamento(locadora);
                            break;
                        case 2:
                            ConsultarTipoEquipamento(locadora);
                            break;
                        case 3:
                            CadastrarEquipamento(locadora);
                            break;
                        case 4:
                            RegistrarContratoLocacao(locadora);
                            break;
                        case 5:
                            ConsultarContratosLocacao(locadora);
                            break;
                        case 6:
                            LiberarContratoLocacao(locadora);
                            break;
                        case 7:
                            ConsultarContratosLiberados(locadora);
                            break;
                        case 8:
                            DevolverEquipamentosContrato(locadora);
                            break;
                        case 0:
                            Console.WriteLine("Encerrando o sistema...");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro: " + ex.Message);
                }

                if (opcao != 0)
                {
                    Pausar();
                }
            } while (opcao != 0);
        }

        private static void ExibirMenu()
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("              SISTEMA DE LOCAÇÃO DE EQUIPAMENTOS            ");
            Console.WriteLine("============================================================");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Cadastrar tipo de equipamento");
            Console.WriteLine("2. Consultar tipo de equipamento (com os respectivos itens cadastrados)");
            Console.WriteLine("3. Cadastrar equipamento (item em um determinado tipo)");
            Console.WriteLine("4. Registrar Contrato de Locação");
            Console.WriteLine("5. Consultar Contratos de Locação (com os respectivos itens contratados)");
            Console.WriteLine("6. Liberar Contrato de Locação");
            Console.WriteLine("7. Consultar Contratos de Locação liberados (com os respectivos itens)");
            Console.WriteLine("8. Devolver equipamentos de Contrato de Locação liberado");
            Console.WriteLine("------------------------------------------------------------");
        }

        private static void CadastrarTipoEquipamento(Locadora locadora)
        {
            Console.WriteLine("--- 1. Cadastrar Tipo de Equipamento ---");
            string nome = LerTextoObrigatorio("Nome/Descrição do tipo (ex: Computador, Datashow): ");
            decimal valorDiaria = LerDecimalPositivo("Valor da locação diária (R$): ");

            TipoEquipamento tipo = locadora.CadastrarTipoEquipamento(nome, valorDiaria);
            Console.WriteLine("\nTipo de equipamento cadastrado com sucesso!");
            Console.WriteLine(tipo);
        }

        private static void ConsultarTipoEquipamento(Locadora locadora)
        {
            Console.WriteLine("--- 2. Consultar Tipo de Equipamento ---");
            if (locadora.TiposEquipamentos.Count == 0)
            {
                Console.WriteLine("Nenhum tipo de equipamento cadastrado.");
                return;
            }

            ListarTiposResumido(locadora);
            int id = LerInteiro("\nInforme o ID do tipo para consultar (ou 0 para listar todos): ", 0, int.MaxValue);

            List<TipoEquipamento> tiposParaExibir;
            if (id == 0)
            {
                tiposParaExibir = locadora.TiposEquipamentos;
            }
            else
            {
                TipoEquipamento encontrado = locadora.BuscarTipoPorId(id);
                if (encontrado == null)
                {
                    Console.WriteLine("Tipo de equipamento não encontrado.");
                    return;
                }
                tiposParaExibir = new List<TipoEquipamento> { encontrado };
            }

            foreach (TipoEquipamento tipo in tiposParaExibir)
            {
                Console.WriteLine("\n" + tipo);
                if (tipo.Itens.Count == 0)
                {
                    Console.WriteLine("  (Nenhum item cadastrado neste tipo)");
                }
                else
                {
                    Console.WriteLine("  Itens cadastrados:");
                    foreach (Equipamento item in tipo.Itens)
                    {
                        Console.WriteLine("   - Patrimônio: {0} | Status: {1}", item.Patrimonio, item.ObterStatus());
                    }

                    if (tipo.FilaDisponibilidade.Count > 0)
                    {
                        string ordemFila = string.Join(" -> ", tipo.FilaDisponibilidade.Select(e => e.Patrimonio));
                        Console.WriteLine("  Fila de disponibilidade (próximo -> último): {0}", ordemFila);
                    }
                    else
                    {
                        Console.WriteLine("  Fila de disponibilidade: (vazia)");
                    }
                }
            }
        }

        private static void CadastrarEquipamento(Locadora locadora)
        {
            Console.WriteLine("--- 3. Cadastrar Equipamento (Item) ---");
            if (locadora.TiposEquipamentos.Count == 0)
            {
                Console.WriteLine("Cadastre ao menos um tipo de equipamento antes de cadastrar itens.");
                return;
            }

            ListarTiposResumido(locadora);
            int idTipo = LerInteiro("\nInforme o ID do tipo de equipamento: ", 1, int.MaxValue);
            TipoEquipamento tipo = locadora.BuscarTipoPorId(idTipo);
            if (tipo == null)
            {
                Console.WriteLine("Tipo de equipamento não encontrado.");
                return;
            }

            string patrimonio = LerTextoObrigatorio("Identificação de patrimônio: ");
            bool avariado = LerSimNao("O item está avariado? (S/N): ");

            Equipamento equipamento = locadora.CadastrarEquipamento(idTipo, patrimonio, avariado);
            Console.WriteLine("\nEquipamento cadastrado com sucesso!");
            Console.WriteLine(equipamento);
        }

        private static void RegistrarContratoLocacao(Locadora locadora)
        {
            Console.WriteLine("--- 4. Registrar Contrato de Locação ---");
            if (locadora.TiposEquipamentos.Count == 0)
            {
                Console.WriteLine("Não há tipos de equipamentos cadastrados para locação.");
                return;
            }

            if (!locadora.TiposEquipamentos.Any(t => t.QuantidadeDisponivel > 0))
            {
                Console.WriteLine("Não há equipamentos disponíveis em estoque para registrar contrato.");
                return;
            }

            string cliente = LerTextoObrigatorio("Nome/Identificação do cliente: ");
            DateTime dataSaida = LerData("Data de saída prevista (dd/MM/aaaa): ");
            DateTime dataRetorno;

            while (true)
            {
                dataRetorno = LerData("Data de retorno prevista (dd/MM/aaaa): ");
                if (dataRetorno.Date < dataSaida.Date)
                {
                    Console.WriteLine("A data de retorno não pode ser anterior à data de saída.");
                    continue;
                }
                break;
            }

            List<KeyValuePair<int, int>> itensSolicitados = new List<KeyValuePair<int, int>>();
            bool adicionarMais;

            do
            {
                Console.WriteLine();
                ListarTiposResumido(locadora);
                int idTipo = LerInteiro("\nInforme o ID do tipo de equipamento desejado: ", 1, int.MaxValue);
                TipoEquipamento tipo = locadora.BuscarTipoPorId(idTipo);

                if (tipo == null)
                {
                    Console.WriteLine("Tipo de equipamento não encontrado.");
                }
                else
                {
                    int jaSolicitado = itensSolicitados.Where(i => i.Key == idTipo).Sum(i => i.Value);
                    int disponivelRestante = tipo.QuantidadeDisponivel - jaSolicitado;

                    if (disponivelRestante <= 0)
                    {
                        Console.WriteLine("Quantidade indisponível para '{0}', apenas {1} no estoque.",
                            tipo.Nome, tipo.QuantidadeDisponivel);
                    }
                    else
                    {
                        int quantidade = LerInteiro("Quantidade desejada: ", 1, int.MaxValue);
                        if (quantidade > disponivelRestante)
                        {
                            if (jaSolicitado > 0)
                            {
                                Console.WriteLine("Quantidade indisponível, apenas {0} no estoque ({1} já adicionada(s) ao contrato).",
                                    tipo.QuantidadeDisponivel, jaSolicitado);
                            }
                            else
                            {
                                Console.WriteLine("Quantidade indisponível, apenas {0} no estoque.",
                                    tipo.QuantidadeDisponivel);
                            }
                        }
                        else
                        {
                            itensSolicitados.Add(new KeyValuePair<int, int>(idTipo, quantidade));
                            Console.WriteLine("Item adicionado ao contrato: {0} x{1}.", tipo.Nome, quantidade);
                        }
                    }
                }

                if (itensSolicitados.Count == 0)
                {
                    if (!LerSimNao("Nenhum equipamento adicionado. Deseja tentar selecionar outro item? (S/N): "))
                    {
                        Console.WriteLine("Registro de contrato cancelado.");
                        return;
                    }
                    adicionarMais = true;
                }
                else
                {
                    adicionarMais = LerSimNao("Deseja adicionar outro tipo de equipamento ao contrato? (S/N): ");
                }
            } while (adicionarMais);

            ContratoLocacao contrato = locadora.RegistrarContrato(cliente, dataSaida, dataRetorno, itensSolicitados);
            Console.WriteLine("\nContrato registrado com sucesso!");
            ExibirDetalhesContrato(contrato, exibirPilhaLiberados: false);
        }

        private static void ConsultarContratosLocacao(Locadora locadora)
        {
            Console.WriteLine("--- 5. Consultar Contratos de Locação ---");
            if (locadora.Contratos.Count == 0)
            {
                Console.WriteLine("Nenhum contrato de locação registrado.");
                return;
            }

            Console.WriteLine("Contratos registrados:");
            foreach (ContratoLocacao c in locadora.Contratos)
            {
                Console.WriteLine("  " + c);
            }

            int numero = LerInteiro("\nInforme o número do contrato para detalhar (ou 0 para detalhar todos): ", 0, int.MaxValue);
            List<ContratoLocacao> lista = SelecionarContratos(locadora.Contratos, numero);
            if (lista == null)
                return;

            foreach (ContratoLocacao contrato in lista)
            {
                Console.WriteLine();
                ExibirDetalhesContrato(contrato, exibirPilhaLiberados: false);
            }
        }

        private static void LiberarContratoLocacao(Locadora locadora)
        {
            Console.WriteLine("--- 6. Liberar Contrato de Locação ---");
            List<ContratoLocacao> pendentes = locadora.Contratos.Where(c => !c.Liberado).ToList();

            if (pendentes.Count == 0)
            {
                Console.WriteLine("Não há contratos aguardando liberação.");
                return;
            }

            Console.WriteLine("Contratos aguardando liberação:");
            foreach (ContratoLocacao c in pendentes)
            {
                Console.WriteLine("  " + c);
            }

            int numero = LerInteiro("\nInforme o número do contrato que deseja liberar: ", 1, int.MaxValue);
            string mensagem;
            bool sucesso = locadora.LiberarContrato(numero, out mensagem);

            Console.WriteLine("\n" + mensagem);
            if (sucesso)
            {
                ContratoLocacao contrato = locadora.BuscarContratoPorNumero(numero);
                ExibirPilhaLiberados(contrato);
            }
        }

        private static void ConsultarContratosLiberados(Locadora locadora)
        {
            Console.WriteLine("--- 7. Consultar Contratos de Locação Liberados ---");
            List<ContratoLocacao> liberados = locadora.ListarContratosLiberados();

            if (liberados.Count == 0)
            {
                Console.WriteLine("Não há contratos de locação liberados no momento.");
                return;
            }

            Console.WriteLine("Contratos liberados:");
            foreach (ContratoLocacao c in liberados)
            {
                Console.WriteLine("  " + c);
            }

            int numero = LerInteiro("\nInforme o número do contrato para detalhar (ou 0 para detalhar todos): ", 0, int.MaxValue);
            List<ContratoLocacao> lista = SelecionarContratos(liberados, numero);
            if (lista == null)
                return;

            foreach (ContratoLocacao contrato in lista)
            {
                Console.WriteLine();
                ExibirDetalhesContrato(contrato, exibirPilhaLiberados: true);
            }
        }

        private static void DevolverEquipamentosContrato(Locadora locadora)
        {
            Console.WriteLine("--- 8. Devolver Equipamentos de Contrato Liberado ---");
            List<ContratoLocacao> liberados = locadora.ListarContratosLiberados();

            if (liberados.Count == 0)
            {
                Console.WriteLine("Não há contratos liberados pendentes de devolução.");
                return;
            }

            Console.WriteLine("Contratos liberados:");
            foreach (ContratoLocacao c in liberados)
            {
                Console.WriteLine("  " + c);
            }

            int numero = LerInteiro("\nInforme o número do contrato para realizar a devolução: ", 1, int.MaxValue);
            ContratoLocacao contrato = liberados.FirstOrDefault(c => c.Numero == numero);

            if (contrato == null)
            {
                Console.WriteLine("Contrato liberado não encontrado com esse número.");
                return;
            }

            Console.WriteLine("\nIniciando conferência de devolução (ordem da pilha de saída):");
            while (contrato.PossuiItensParaDevolver)
            {
                Equipamento item = contrato.RetirarProximoItemDevolucao();
                Console.WriteLine("\nItem retirado da pilha: Patrimônio {0} ({1})", item.Patrimonio, item.Tipo.Nome);
                bool avariado = LerSimNao("O equipamento apresentou avaria? (S/N): ");

                item.Tipo.DevolverEquipamento(item, avariado);

                if (avariado)
                {
                    Console.WriteLine("-> Item marcado como AVARIADO e mantido fora da fila de disponibilidade.");
                }
                else
                {
                    Console.WriteLine("-> Item devolvido ao final da fila de disponibilidade de '{0}'.", item.Tipo.Nome);
                }
            }

            decimal valorDevido = locadora.FinalizarDevolucaoContrato(contrato.Numero);

            Console.WriteLine("\n------------------------------------------------------------");
            Console.WriteLine("Todos os equipamentos do Contrato #{0} foram devolvidos!", contrato.Numero);
            Console.WriteLine("Período: {0:dd/MM/yyyy} a {1:dd/MM/yyyy} ({2} diária(s))",
                contrato.DataSaida, contrato.DataRetorno, contrato.QuantidadeDiarias);
            Console.WriteLine("Valor devido referente à locação: {0}", valorDevido.ToString("C", CulturaPtBr));
            Console.WriteLine("Contrato removido dos controles da empresa.");
            Console.WriteLine("------------------------------------------------------------");
        }

        private static void ListarTiposResumido(Locadora locadora)
        {
            Console.WriteLine("Tipos de equipamentos cadastrados:");
            foreach (TipoEquipamento tipo in locadora.TiposEquipamentos)
            {
                Console.WriteLine("  " + tipo);
            }
        }

        private static List<ContratoLocacao> SelecionarContratos(List<ContratoLocacao> origem, int numero)
        {
            if (numero == 0)
                return origem;

            ContratoLocacao contrato = origem.FirstOrDefault(c => c.Numero == numero);
            if (contrato == null)
            {
                Console.WriteLine("Contrato não encontrado.");
                return null;
            }

            return new List<ContratoLocacao> { contrato };
        }

        private static void ExibirDetalhesContrato(ContratoLocacao contrato, bool exibirPilhaLiberados)
        {
            Console.WriteLine(contrato);
            Console.WriteLine("  Itens contratados:");
            foreach (ItemContrato item in contrato.ItensSolicitados)
            {
                Console.WriteLine("   - " + item);
            }

            if (exibirPilhaLiberados && contrato.Liberado)
            {
                ExibirPilhaLiberados(contrato);
            }
        }

        private static void ExibirPilhaLiberados(ContratoLocacao contrato)
        {
            Console.WriteLine("  Itens disponibilizados (Pilha - do topo para a base):");
            if (contrato.ItensLiberados.Count == 0)
            {
                Console.WriteLine("   (vazia)");
                return;
            }

            int posicao = 1;
            foreach (Equipamento eq in contrato.ItensLiberados)
            {
                Console.WriteLine("   {0}. Patrimônio: {1} | Tipo: {2}", posicao++, eq.Patrimonio, eq.Tipo.Nome);
            }
        }

        private static string LerTextoObrigatorio(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string entrada = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(entrada))
                    return entrada.Trim();

                Console.WriteLine("Entrada obrigatória. Tente novamente.");
            }
        }

        private static int LerInteiro(string prompt, int minimo, int maximo)
        {
            while (true)
            {
                Console.Write(prompt);
                string entrada = Console.ReadLine();
                int valor;
                if (int.TryParse(entrada, out valor) && valor >= minimo && valor <= maximo)
                    return valor;

                Console.WriteLine("Valor inválido. Informe um número inteiro entre {0} e {1}.", minimo, maximo);
            }
        }

        private static decimal LerDecimalPositivo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string entrada = (Console.ReadLine() ?? string.Empty).Trim();
                decimal valor;

                CultureInfo cultura = (entrada.Contains(".") && !entrada.Contains(","))
                    ? CultureInfo.InvariantCulture
                    : CulturaPtBr;

                if (decimal.TryParse(entrada, NumberStyles.Number, cultura, out valor) && valor > 0)
                    return valor;

                Console.WriteLine("Valor inválido. Informe um valor numérico maior que zero (ex: 50,00).");
            }
        }

        private static DateTime LerData(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string entrada = (Console.ReadLine() ?? string.Empty).Trim();
                DateTime data;

                if (DateTime.TryParseExact(entrada, "dd/MM/yyyy", CulturaPtBr, DateTimeStyles.None, out data))
                    return data;

                if (DateTime.TryParse(entrada, CulturaPtBr, DateTimeStyles.None, out data))
                    return data;

                Console.WriteLine("Data inválida. Utilize o formato dd/MM/aaaa (ex: 10/12/2026).");
            }
        }

        private static bool LerSimNao(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string entrada = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
                if (entrada == "S" || entrada == "SIM")
                    return true;
                if (entrada == "N" || entrada == "NAO" || entrada == "NÃO")
                    return false;

                Console.WriteLine("Responda com S (Sim) ou N (Não).");
            }
        }

        private static void Pausar()
        {
            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey(true);
                Console.Clear();
            }
            else
            {
                Console.WriteLine();
            }
        }
    }
}
