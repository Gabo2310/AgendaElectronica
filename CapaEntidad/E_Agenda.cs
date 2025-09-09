using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class E_Agenda
    {
        private int _ID_Agen;
        private string _codigo;
        private string _nombre;
        private string _apellido;
        private string _direccion;
        private string _telefono;
        private DateTime _fechCita;



        public int ID_Agen
        {

            get
            {
                return _ID_Agen;
            }

            set
            {
                _ID_Agen = value;
            }
        }

        public string codigo
        {

            get
            {
                return _codigo;
            }

            set
            {
                _codigo = value;
            }
        }

        public string nombre
        {

            get
            {
                return _nombre;
            }

            set
            {
                _nombre = value;
            }
        }

        public string apellido
        {

            get
            {
                return _apellido;
            }

            set
            {
                _apellido = value;
            }
        }

        public string direccion
        {

            get
            {
                return _direccion;
            }

            set
            {
                _direccion = value;
            }
        }

        public string telefono
        {

            get
            {
                return _telefono;
            }

            set
            {
                _telefono = value;
            }
        }

        public DateTime fechCita
        {

            get
            {
                return _fechCita;
            }

            set
            {
                _fechCita = value;
            }
        }
    }
}
