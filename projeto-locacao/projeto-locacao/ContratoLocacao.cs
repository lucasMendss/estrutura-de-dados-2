using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace projeto_locacao
{
    public class ContratoLocacao
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        public int Numero { get; private set; }
        public string Cliente { get; set; }
        public DateTime DataSaida { get; set; }
        public DateTime DataRetorno { get; set; }
        public List<ItemContrato> ItensSolicitados { get; private set; }
        public Stack<Equipamento> ItensLiberados { get; private set; }
        public bool Liberado { get; private set; }

        public int QuantidadeDiarias
        {
            get
            {
                int dias = (DataRetorno.Date - DataSaida.Date).Days;
                return dias < 1 ? 1 : dias;
            }
        }

        public bool PossuiItensParaDevolver
        {
            get { return ItensLiberados.Count > 0; }
        }

        public ContratoLocacao(int numero, string cliente, DateTime dataSaida, DateTime dataRetorno)
        {
            if (numero <= 0)
                throw new ArgumentException("O número do contrato deve ser positivo.", nameof(numero));
            if (string.IsNullOrWhiteSpace(cliente))
                throw new ArgumentException("A identificação do cliente não pode ser vazia.", nameof(cliente));
            if (dataRetorno.Date < dataSaida.Date)
                throw new ArgumentException("A data de retorno não pode ser anterior à data de saída.", nameof(dataRetorno));

            Numero = numero;
            Cliente = cliente.Trim();
            DataSaida = dataSaida.Date;
            DataRetorno = dataRetorno.Date;
            ItensSolicitados = new List<ItemContrato>();
            ItensLiberados = new Stack<Equipamento>();
            Liberado = false;
        }

        public void AdicionarItem(TipoEquipamento tipo, int quantidade)
        {
            if (Liberado)
                throw new InvalidOperationException("Não é possível alterar itens de um contrato já liberado.");
            if (tipo == null)
                throw new ArgumentNullException(nameof(tipo));
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.", nameof(quantidade));

            ItemContrato existente = ItensSolicitados.FirstOrDefault(i => i.Tipo.Id == tipo.Id);
            if (existente != null)
            {
                existente.AdicionarQuantidade(quantidade);
            }
            else
            {
                ItensSolicitados.Add(new ItemContrato(tipo, quantidade));
            }
        }

        public bool PodeSerLiberado(out string motivo)
        {
            if (Liberado)
            {
                motivo = "Este contrato já foi liberado anteriormente.";
                return false;
            }

            if (ItensSolicitados.Count == 0)
            {
                motivo = "O contrato não possui equipamentos solicitados.";
                return false;
            }

            foreach (ItemContrato item in ItensSolicitados)
            {
                if (item.Tipo.QuantidadeDisponivel < item.Quantidade)
                {
                    motivo = string.Format(
                        "Estoque disponível insuficiente para '{0}': solicitado {1}, disponível {2}.",
                        item.Tipo.Nome, item.Quantidade, item.Tipo.QuantidadeDisponivel);
                    return false;
                }
            }

            motivo = string.Empty;
            return true;
        }

        public void Liberar()
        {
            string motivo;
            if (!PodeSerLiberado(out motivo))
                throw new InvalidOperationException(motivo);

            foreach (ItemContrato itemSolicitado in ItensSolicitados)
            {
                for (int i = 0; i < itemSolicitado.Quantidade; i++)
                {
                    Equipamento equipamento = itemSolicitado.Tipo.RetirarProximoDisponivel();
                    if (equipamento == null)
                        throw new InvalidOperationException("Falha inesperada ao alocar equipamento do estoque.");

                    ItensLiberados.Push(equipamento);
                }
            }

            Liberado = true;
        }

        public Equipamento RetirarProximoItemDevolucao()
        {
            if (ItensLiberados.Count == 0)
                return null;

            return ItensLiberados.Pop();
        }

        public decimal CalcularValorDiarioTotal()
        {
            return ItensSolicitados.Sum(i => i.CalcularValorDiario());
        }

        public decimal CalcularValorTotal()
        {
            return CalcularValorDiarioTotal() * QuantidadeDiarias;
        }

        public override string ToString()
        {
            string status = Liberado ? "Liberado" : "Aguardando Liberação";
            return string.Format(
                "Contrato #{0} | Cliente: {1} | Saída: {2:dd/MM/yyyy} | Retorno: {3:dd/MM/yyyy} ({4} diária(s)) | Status: {5} | Valor Previsto: {6}",
                Numero,
                Cliente,
                DataSaida,
                DataRetorno,
                QuantidadeDiarias,
                status,
                CalcularValorTotal().ToString("C", CulturaPtBr));
        }
    }
}
