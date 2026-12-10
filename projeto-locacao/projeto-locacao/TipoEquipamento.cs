using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace projeto_locacao
{
    public class TipoEquipamento
    {
        private static readonly CultureInfo CulturaPtBr = CultureInfo.GetCultureInfo("pt-BR");

        public int Id { get; private set; }
        public string Nome { get; set; }
        public decimal ValorDiaria { get; set; }
        public List<Equipamento> Itens { get; private set; }
        public Queue<Equipamento> FilaDisponibilidade { get; private set; }

        public int QuantidadeTotal
        {
            get { return Itens.Count; }
        }

        public int QuantidadeDisponivel
        {
            get { return FilaDisponibilidade.Count; }
        }

        public TipoEquipamento(int id, string nome, decimal valorDiaria)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do tipo de equipamento deve ser positivo.", nameof(id));
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do tipo de equipamento não pode ser vazio.", nameof(nome));
            if (valorDiaria <= 0)
                throw new ArgumentException("O valor da diária deve ser maior que zero.", nameof(valorDiaria));

            Id = id;
            Nome = nome.Trim();
            ValorDiaria = valorDiaria;
            Itens = new List<Equipamento>();
            FilaDisponibilidade = new Queue<Equipamento>();
        }

        public bool ContemPatrimonio(string patrimonio)
        {
            if (string.IsNullOrWhiteSpace(patrimonio))
                return false;

            return Itens.Any(i => string.Equals(i.Patrimonio, patrimonio.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public void AdicionarEquipamento(Equipamento equipamento)
        {
            if (equipamento == null)
                throw new ArgumentNullException(nameof(equipamento));

            if (ContemPatrimonio(equipamento.Patrimonio))
                throw new InvalidOperationException("Já existe um item cadastrado com este patrimônio neste tipo.");

            Itens.Add(equipamento);

            if (!equipamento.Avariado)
            {
                FilaDisponibilidade.Enqueue(equipamento);
            }
        }

        public Equipamento RetirarProximoDisponivel()
        {
            if (FilaDisponibilidade.Count == 0)
                return null;

            Equipamento item = FilaDisponibilidade.Dequeue();
            item.Locado = true;
            return item;
        }

        public void DevolverEquipamento(Equipamento equipamento, bool avariado)
        {
            if (equipamento == null)
                throw new ArgumentNullException(nameof(equipamento));

            equipamento.Locado = false;
            equipamento.Avariado = avariado;

            // Somente retorna para o fim da fila de disponibilidade se não estiver avariado
            if (!avariado)
            {
                FilaDisponibilidade.Enqueue(equipamento);
            }
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} | Diária: {2} | Total: {3} | Disponíveis: {4}",
                Id, Nome, ValorDiaria.ToString("C", CulturaPtBr), QuantidadeTotal, QuantidadeDisponivel);
        }
    }
}
