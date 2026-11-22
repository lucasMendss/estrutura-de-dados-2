using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_transporte_pilhas
{
    public class Garagens
    {
        private readonly List<Garagem> listaGaragens;

        public Garagens()
        {
            listaGaragens = new List<Garagem>();
        }

        public IEnumerable<Garagem> Todas
        {
            get { return listaGaragens; }
        }

        public void CadastrarGaragem(Garagem garagem)
        {
            if (garagem == null)
            {
                throw new ArgumentNullException("garagem");
            }

            if (listaGaragens.Any(item => item.Id == garagem.Id))
            {
                throw new InvalidOperationException("Já existe uma garagem com esse ID.");
            }

            if (ObterPorLocal(garagem.Local) != null)
            {
                throw new InvalidOperationException("Já existe uma garagem nesse local.");
            }

            listaGaragens.Add(garagem);
        }

        public Garagem ObterPorLocal(string local)
        {
            return listaGaragens.FirstOrDefault(garagem =>
                string.Equals(garagem.Local, local, StringComparison.OrdinalIgnoreCase));
        }

        public Garagem ObterPorId(int id)
        {
            return listaGaragens.FirstOrDefault(garagem => garagem.Id == id);
        }

        public int ProximoId()
        {
            return listaGaragens.Any() ? listaGaragens.Max(garagem => garagem.Id) + 1 : 1;
        }
    }
}
