using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Models
{
    public class Usuarios
    {
        public string codigo { get; set; }
        public string prestador { get; set; }
        public string paliativo { get; set; }
        public string requiere_reclamacion { get; set; }
        public string pre_factura { get; set; }
        public string tipo { get; set; }
        public string plan { get; set; }
        public string nombre_proveedor { get; set; }
        public string tipo_print { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public string usuarioID { get; set; }
        public string nombre { get; set; }
        public string identificacion { get; set; }
        public List<SelectListItem> sucursales { get; set; }
        public string sucursal { get; set; }
        public string rol { get; set; }
        public List<SelectListItem> roles { get; set; }
        public string impresora { get; set; }
        public string estatus { get; set; }
        public List<SelectListItem> ListaEstatus { get; set; }
        public string contrasena { get; set; }
        public string RNC { get; set; }
        public string CambiaEmpresa { get; set; }
        public string Telemedicina { get; set; }
        public string Seg_Telefonico { get; set; }

        public string act_educativa { get; set; }
        public string requiere_reg_enc { get; set; }
        public string cambia_precio { get; set; }

        public string restricciones_rec_enc { get; set; }
        public string validaPrograma { get; set; }
        [Required(ErrorMessage = "El correo es requerido")]
        [RegularExpression(
       @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "El correo electrónico no es válido")]
        public string email { get; set; }
        public string ind_doble_auth { get; set; }
        // public string Paliativo { get; set; }

        public string errCode { get; set; }

        public string errMsg { get; set; }

        public Usuarios() {
            sucursales = new List<SelectListItem>();
            ListaEstatus = new List<SelectListItem>();
            roles = new List<SelectListItem>();
            ListaEstatus.Add(new SelectListItem() { Text = "Normal (hoja 8.5 x 11)", Value = "N" });
            ListaEstatus.Add(new SelectListItem() { Text = "Punto de venta - Térmica", Value = "T" });
            ListaEstatus.Add(new SelectListItem() { Text = "Punto de venta - Matricial", Value = "M" });
        }
    }

    public class Credenciales{
        public string passActual { get; set; }
        public string passNuevo { get; set; }
        public string passRepetir { get; set; }
        public string usuario { get; set; }
    }
}