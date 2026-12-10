using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_locacao
{
    public class Locadora
    {
        private int _proximoIdTipo = 1;
        private int _proximoNumeroContrato = 1;

        public List<TipoEquipamento> TiposEquipamentos { get; private set; }
        public List<ContratoLocacao> Contratos { get; private set; }

        public Locadora()
        {
            TiposEquipamentos = new List<TipoEquipamento>();
            Contratos = new List<ContratoLocacao>();
        }

        public TipoEquipamento CadastrarTipoEquipamento(string nome, decimal valorDiaria)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do tipo de equipamento é obrigatório.", nameof(nome));

            bool jaExiste = TiposEquipamentos.Any(t =>
                string.Equals(t.Nome, nome.Trim(), StringComparison.OrdinalIgnoreCase));

            if (jaExiste)
                throw new InvalidOperationException("Já existe um tipo de equipamento cadastrado com esse nome.");

            TipoEquipamento tipo = new TipoEquipamento(_proximoIdTipo++, nome, valorDiaria);
            TiposEquipamentos.Add(tipo);
            return tipo;
        }

        public TipoEquipamento BuscarTipoPorId(int id)
        {
            return TiposEquipamentos.FirstOrDefault(t => t.Id == id);
        }

        public bool PatrimonioExiste(string patrimonio)
        {
            if (string.IsNullOrWhiteSpace(patrimonio))
                return false;

            return TiposEquipamentos.Any(t => t.ContemPatrimonio(patrimonio));
        }

        public Equipamento CadastrarEquipamento(int idTipo, string patrimonio, bool avariado = false)
        {
            TipoEquipamento tipo = BuscarTipoPorId(idTipo);
            if (tipo == null)
                throw new InvalidOperationException("Tipo de equipamento não encontrado.");

            if (PatrimonioExiste(patrimonio))
                throw new InvalidOperationException("Já existe um equipamento cadastrado com este patrimônio.");

            Equipamento equipamento = new Equipamento(patrimonio, tipo, avariado);
            tipo.AdicionarEquipamento(equipamento);
            return equipamento;
        }

        public ContratoLocacao RegistrarContrato(
            string cliente,
            DateTime dataSaida,
            DateTime dataRetorno,
            IEnumerable<KeyValuePair<int, int>> itensPorTipoId)
        {
            if (itensPorTipoId == null)
                throw new ArgumentNullException(nameof(itensPorTipoId));

            List<KeyValuePair<int, int>> listaItens = itensPorTipoId.ToList();
            if (listaItens.Count == 0)
                throw new InvalidOperationException("O contrato deve possuir pelo menos um equipamento.");

            ContratoLocacao contrato = new ContratoLocacao(
                _proximoNumeroContrato, cliente, dataSaida, dataRetorno);

            foreach (KeyValuePair<int, int> par in listaItens)
            {
                TipoEquipamento tipo = BuscarTipoPorId(par.Key);
                if (tipo == null)
                    throw new InvalidOperationException(string.Format("Tipo de equipamento ID {0} não encontrado.", par.Key));

                contrato.AdicionarItem(tipo, par.Value);
            }

            foreach (ItemContrato item in contrato.ItensSolicitados)
            {
                if (item.Quantidade > item.Tipo.QuantidadeDisponivel)
                {
                    throw new InvalidOperationException(string.Format(
                        "Quantidade indisponível para '{0}', apenas {1} no estoque.",
                        item.Tipo.Nome, item.Tipo.QuantidadeDisponivel));
                }
            }

            _proximoNumeroContrato++;
            Contratos.Add(contrato);
            return contrato;
        }

        public ContratoLocacao BuscarContratoPorNumero(int numero)
        {
            return Contratos.FirstOrDefault(c => c.Numero == numero);
        }

        public List<ContratoLocacao> ListarContratosLiberados()
        {
            return Contratos.Where(c => c.Liberado).ToList();
        }

        public bool LiberarContrato(int numeroContrato, out string mensagem)
        {
            ContratoLocacao contrato = BuscarContratoPorNumero(numeroContrato);
            if (contrato == null)
            {
                mensagem = "Contrato não encontrado.";
                return false;
            }

            if (!contrato.PodeSerLiberado(out mensagem))
            {
                return false;
            }

            contrato.Liberar();
            mensagem = string.Format("Contrato #{0} liberado com sucesso! {1} item(ns) alocado(s) na pilha de saída.",
                contrato.Numero, contrato.ItensLiberados.Count);
            return true;
        }

        public decimal FinalizarDevolucaoContrato(int numeroContrato)
        {
            ContratoLocacao contrato = BuscarContratoPorNumero(numeroContrato);
            if (contrato == null)
                throw new InvalidOperationException("Contrato não encontrado.");

            if (!contrato.Liberado)
                throw new InvalidOperationException("O contrato ainda não foi liberado.");

            if (contrato.PossuiItensParaDevolver)
                throw new InvalidOperationException("Ainda existem itens pendentes de devolução neste contrato.");

            decimal valorDevido = contrato.CalcularValorTotal();
            Contratos.Remove(contrato);
            return valorDevido;
        }
    }
}
