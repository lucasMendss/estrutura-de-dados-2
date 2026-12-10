using System;

namespace projeto_locacao
{
    public class Equipamento
    {
        public string Patrimonio { get; private set; }
        public bool Avariado { get; set; }
        public bool Locado { get; set; }
        public TipoEquipamento Tipo { get; private set; }

        public Equipamento(string patrimonio, TipoEquipamento tipo, bool avariado = false)
        {
            if (string.IsNullOrWhiteSpace(patrimonio))
                throw new ArgumentException("A identificação de patrimônio não pode ser vazia.", nameof(patrimonio));

            if (tipo == null)
                throw new ArgumentNullException(nameof(tipo));

            Patrimonio = patrimonio.Trim();
            Tipo = tipo;
            Avariado = avariado;
            Locado = false;
        }

        public string ObterStatus()
        {
            if (Avariado)
                return "Avariado (Indisponível)";
            if (Locado)
                return "Locado";
            return "Disponível";
        }

        public override string ToString()
        {
            return string.Format("Patrimônio: {0} | Tipo: {1} | Status: {2}",
                Patrimonio, Tipo.Nome, ObterStatus());
        }

        public override bool Equals(object obj)
        {
            Equipamento outro = obj as Equipamento;
            if (outro == null)
                return false;

            return string.Equals(Patrimonio, outro.Patrimonio, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return Patrimonio.ToUpperInvariant().GetHashCode();
        }
    }
}
