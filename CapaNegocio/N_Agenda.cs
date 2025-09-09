using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using CapaDatos;

namespace CapaNegocio
{
    public class N_Agenda
    {
        D_Agenda objAgend = new D_Agenda();

        public List<E_Agenda> ListarAgenda(string buscar)
        {
            return objAgend.ListarAgendas(buscar);
        }

        public void InsertandoAgenda(E_Agenda Agenda)
        {
            objAgend.InsertAgenda(Agenda);
        }

        public void EditandoAgenda(E_Agenda Agenda)
        {
            objAgend.EditAgenda(Agenda);
        }

        public void EliminandoAgenda(E_Agenda Agenda)
        {
            objAgend.EliminarAgenda(Agenda);
        }
    }
}
