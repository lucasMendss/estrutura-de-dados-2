using System.Collections.Generic;
using System.Linq;

namespace projeto_atendimento
{
    internal class Guiches
    {
        private readonly List<Guiche> listaGuiches;

        public List<Guiche> ListaGuiches => listaGuiches;

        public Guiches()
        {
            listaGuiches = new List<Guiche>();
        }

        public void adicionar(Guiche guiche)
        {
            if (guiche != null)
            {
                listaGuiches.Add(guiche);
            }
        }

        public Guiche obterPorId(int id)
        {
            return listaGuiches.FirstOrDefault(g => g.Id == id);
        }
    }
}
