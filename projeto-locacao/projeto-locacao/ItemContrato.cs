using System;
using System.Globalization;

namespace projeto_locacao
{
    public class ItemContrato
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        public TipoEquipamento Tipo { get; private set; }
        public int Quantidade { get; private set; }

        public ItemContrato(TipoEquipamento tipo, int quantidade)
        {
            if (tipo == null)
                throw new ArgumentNullException(nameof(tipo));
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.", nameof(quantidade));

            Tipo = tipo;
            Quantidade = quantidade;
        }

        public void AdicionarQuantidade(int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade adicional deve ser maior que zero.", nameof(quantidade));

            Quantidade += quantidade;
        }

        public decimal CalcularValorDiario()
        {
            return Tipo.ValorDiaria * Quantidade;
        }

        public override string ToString()
        {
            return string.Format("{0} (ID {1}) - Qtd: {2} x {3}/dia = {4}/dia",
                Tipo.Nome,
                Tipo.Id,
                Quantidade,
                Tipo.ValorDiaria.ToString("C", CulturaPtBr),
                CalcularValorDiario().ToString("C", CulturaPtBr));
        }
    }
}
