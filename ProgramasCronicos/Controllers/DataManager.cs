using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Models;
using ProgramasCronicos.Models.CustomAttributes;
using ProgramasCronicos.Models.RegistroEncuentro;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ProgramasCronicos.Controllers
{
    public class DataManager
    {
        string oraConn = ConfigurationManager.AppSettings["Connection"].ToString();
        string pkg = ConfigurationManager.AppSettings["pkg"].ToString();//"pkg_prestadores_ws";
        string pkgprogramas = ConfigurationManager.AppSettings["pkgprogramas"].ToString();
        string oraConnSql = ConfigurationManager.AppSettings["oraConnSql"].ToString();
        //----------------------------------------------------------------------------------------------------------------
        public DataManager()
        {
            ARSPalicDll.ARSPalicDll dll = new ARSPalicDll.ARSPalicDll();
            oraConnSql = dll.Decrypt(ConfigurationManager.AppSettings["oraConnSql"].ToString());
            oraConn = dll.Decrypt(ConfigurationManager.AppSettings["Connection"].ToString());
        }

        private string validaResult(OracleDataReader dr, string column)

        {
            string valor = "";
            try
            {
                valor = dr[column].ToString();
            }
            catch
            {
                valor = "";
            }
            return valor;
        }

        private int validaIntResult(OracleDataReader dr, string column)
        {
            int valor = 0;
            try
            {
                valor = Convert.ToInt32(dr[column]);
            }
            catch
            {
                valor = 0;
            }
            return valor;
        }



        public Resultado ComprobacionDerechoPadre(string plastico, string prestador, string PrestadorEsPaliativo)
        {
            Resultado r = null;
            DataSet ds = new DataSet();

            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".COMPROBACION_DERECHO", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = long.Parse(plastico);
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = long.Parse(prestador);
                    cmd.Parameters.Add("rOut_Afiliado", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("rOut_Condiciones", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = System.Data.ParameterDirection.Output;
                    cmd.BindByName = true;
                    cmd.Connection.Open();
                    var reader = cmd.ExecuteReader();
                    r = new Resultado();
                    r.CodigoRespuesta = cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString();
                    r.DescripcionRespuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();

                    while (reader.Read())
                    {
                        r.CodigoPDSS = validaResult(reader, "CODIGOPDSS");
                        r.CodigoPre = validaResult(reader, "CODIGOPRE");
                        if (r.CodigoPDSS != "0")
                        {
                            r.ramo = "1";
                        }
                        else if (r.CodigoPre != "0")
                        {
                            r.ramo = "95";
                        }

                        r.TipoIdentificacion = validaResult(reader, "TIPO_IDENTIFICADOR");
                        r.Sexo = validaResult(reader, "SEXO");
                        r.Edad = validaResult(reader, "EDAD");
                        r.Identificacion = validaResult(reader, "IDENTIFICADOR");
                        r.NumeroPlastico = plastico;//validaResult(reader, "NUM_PLA");
                        r.PrimerApellido = validaResult(reader, "PRIMER_APELLIDO");
                        r.PrimerNombre = validaResult(reader, "PRIMER_NOMBRE");
                        r.SegundoApellido = validaResult(reader, "SEGUNDO_APELLIDO");
                        r.SegundoNombre = validaResult(reader, "SEGUNDO_NOMBRE");
                        r.perteneceOtroPSS = validaResult(reader, "PERTENECE_OTRO_PSS");
                        r.CdPerson = validaResult(reader, "CODIGO");
                        r.Pluripatologico = validaResult(reader, "IND_PLURIPATOLOGICO");
                        r.registradoAPP = validaResult(reader, "REG_APP") != "0" ? "SI" : "NO";
                        r.Medicamento = validaResult(reader, "MEDICAMENTO");
                        r.Dialisis = validaResult(reader, "IND_DIALISIS");
                        r.Paliativo = validaResult(reader, "TIPO_PALIATIVO");
                        r.PostCovid = validaResult(reader, "IND_POST_COVID");
                        r.Prestador_programa = validaResult(reader, "Prestador_programa");
                        r.tipo_Programa = validaResult(reader, "tipo_programa");

                        if (r.Identificacion != "")
                        {
                            r.imagen = getImage(r.Identificacion);
                        }
                    }

                    reader.NextResult();
                    while (reader.Read())
                    {
                        r.Preexistencias.Add(validaResult(reader, "DESCRIPCION"));
                    }

                    reader.NextResult();
                    int cuenta = 0;
                    while (reader.Read())
                    {
                        r.ProgramasAsignados.Add(new Programa()
                        {
                            CodigoPrograma = validaResult(reader, "PROGRAMA"),
                            DescripcionPrograma = validaResult(reader, "NOMBRE"),
                            FechaDesde = Convert.ToDateTime(validaResult(reader, "FEC_DES")).ToString("dd/MM/yyyy"),
                            FechaHasta = validaResult(reader, "FEC_HAS"),
                            Estatus = validaResult(reader, "Estatus"),
                            Pluripatologico = validaResult(reader, "IND_PLURIPATOLOGICO"),
                            Periodo = validaResult(reader, "PERIODO"),
                            Capitado = "N",//validaResult(reader, "IND_CAPITADO"),
                            Sub_estatus = validaResult(reader, "sub_ESTATUS"),
                            Prestador = validaResult(reader, "Prestador")


                        });
                        if (r.ProgramasAsignados[cuenta].Capitado == "S")
                        {
                            r.ProgramasAsignados[cuenta].DescripcionPrograma = r.ProgramasAsignados[cuenta].DescripcionPrograma + " (PAQUETE)";
                        }
                        r.Pluripatologico = r.ProgramasAsignados[cuenta].Pluripatologico;
                        cuenta++;
                        r.Periodo = validaResult(reader, "PERIODO");

                    }

                    cmd.Connection.Close();
                }
            }
            if (r.tipo_Programa == "L" && PrestadorEsPaliativo == "S")
            {
                if (r.Prestador_programa != prestador)
                {
                    r.perteneceOtroPSS = "S";
                }

            }
            if (r.tipo_Programa != "L" && PrestadorEsPaliativo == "S")
            {

                r.perteneceOtroPSS = "N";


            }
            if (PrestadorEsPaliativo == "N")
            {
                r.Paliativo = null;
            }


            return r;
        }


        public Resultado ComprobacionDerecho(string plastico, string prestador, string PrestadorEsPaliativo)
        {
            Resultado r = null;
            DataSet ds = new DataSet();

            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".COMPROBACION_DERECHO", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = long.Parse(plastico);
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = long.Parse(prestador);
                    cmd.Parameters.Add("rOut_Afiliado", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("rOut_Condiciones", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = System.Data.ParameterDirection.Output;
                    cmd.BindByName = true;
                    cmd.Connection.Open();
                    var reader = cmd.ExecuteReader();
                    r = new Resultado();
                    r.CodigoRespuesta = cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString();
                    r.DescripcionRespuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();

                    while (reader.Read())
                    {
                        r.CodigoPDSS = validaResult(reader, "CODIGOPDSS");
                        r.CodigoPre = validaResult(reader, "CODIGOPRE");
                        if (r.CodigoPDSS != "0")
                        {
                            r.ramo = "1";
                        }
                        else if (r.CodigoPre != "0")
                        {
                            r.ramo = "95";
                        }

                        r.TipoIdentificacion = validaResult(reader, "TIPO_IDENTIFICADOR");
                        r.Sexo = validaResult(reader, "SEXO");
                        r.Edad = validaResult(reader, "EDAD");
                        r.Identificacion = validaResult(reader, "IDENTIFICADOR");
                        r.NumeroPlastico = plastico;//validaResult(reader, "NUM_PLA");
                        r.PrimerApellido = validaResult(reader, "PRIMER_APELLIDO");
                        r.PrimerNombre = validaResult(reader, "PRIMER_NOMBRE");
                        r.SegundoApellido = validaResult(reader, "SEGUNDO_APELLIDO");
                        r.SegundoNombre = validaResult(reader, "SEGUNDO_NOMBRE");
                        r.perteneceOtroPSS = validaResult(reader, "PERTENECE_OTRO_PSS");
                        r.CdPerson = validaResult(reader, "CODIGO");
                        r.Pluripatologico = validaResult(reader, "IND_PLURIPATOLOGICO");
                        r.registradoAPP = validaResult(reader, "REG_APP") != "0" ? "SI" : "NO";
                        r.Medicamento = validaResult(reader, "MEDICAMENTO");
                        r.Dialisis = validaResult(reader, "IND_DIALISIS");
                        r.Paliativo = validaResult(reader, "TIPO_PALIATIVO");
                        r.PostCovid = validaResult(reader, "IND_POST_COVID");
                        r.Prestador_programa = validaResult(reader, "Prestador_programa");
                        r.tipo_Programa = validaResult(reader, "tipo_programa");
                        r.puede_asignar_programa = validaResult(reader, "IND_APLICA_CRONOGRAMA");
                        if (r.Pluripatologico == "S")
                        {
                            r.puede_asignar_programa = "S";
                        }

                        if (r.Dialisis == "S")
                        {
                            r.puede_asignar_programa = "S";
                        }
                        if (r.Paliativo != "")
                        {
                            r.puede_asignar_programa = "S";
                        }


                        if (r.Identificacion != "")
                        {
                            r.imagen = getImage(r.Identificacion);
                        }
                    }

                    reader.NextResult();
                    while (reader.Read())
                    {
                        r.Preexistencias.Add(validaResult(reader, "DESCRIPCION"));
                    }

                    reader.NextResult();
                    int cuenta = 0;
                    while (reader.Read())
                    {
                        r.ProgramasAsignados.Add(new Programa()
                        {
                            CodigoPrograma = validaResult(reader, "PROGRAMA"),
                            DescripcionPrograma = validaResult(reader, "NOMBRE"),
                            FechaDesde = Convert.ToDateTime(validaResult(reader, "FEC_DES")).ToString("dd/MM/yyyy"),
                            FechaHasta = validaResult(reader, "FEC_HAS"),
                            Estatus = validaResult(reader, "Estatus"),
                            Pluripatologico = validaResult(reader, "IND_PLURIPATOLOGICO"),
                            Periodo = validaResult(reader, "PERIODO"),
                            Capitado = validaResult(reader, "IND_CAPITADO"),
                            Sub_estatus = validaResult(reader, "sub_ESTATUS"),
                            Prestador = validaResult(reader, "Prestador")


                        });
                        if (r.ProgramasAsignados[cuenta].Capitado == "S")
                        {
                            r.ProgramasAsignados[cuenta].DescripcionPrograma = r.ProgramasAsignados[cuenta].DescripcionPrograma + " (PAQUETE)";
                        }
                        r.Pluripatologico = r.ProgramasAsignados[cuenta].Pluripatologico;
                        cuenta++;
                        r.Periodo = validaResult(reader, "PERIODO");

                    }

                    cmd.Connection.Close();
                }
            }
            if (r.tipo_Programa == "L" && PrestadorEsPaliativo == "S")
            {
                if (r.Prestador_programa != prestador)
                {
                    r.perteneceOtroPSS = "S";
                }

            }
            if (r.tipo_Programa != "L" && PrestadorEsPaliativo == "S")
            {

                r.perteneceOtroPSS = "N";


            }
            if (PrestadorEsPaliativo == "N")
            {
                r.Paliativo = null;
            }


            return r;
        }

        public int INGRESAR_DIAGNOSTICO(List<Diagnostico> diag, string cdperson)
        {
            List<Coberturas> lp = new List<Coberturas>();
            int respuesta = 0;
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".INGRESAR_DIAGNOSTICO", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("in_nCdperson", OracleDbType.Int64);
                    cmd.Parameters.Add("in_sDiagnostico", OracleDbType.Varchar2);
                    cmd.Parameters.Add("in_sComentario", OracleDbType.Varchar2).Value = "";
                    cmd.Parameters.Add("out_sRespuesta", OracleDbType.Varchar2, 1000).Direction = ParameterDirection.Output;

                    foreach (var d in diag)
                    {
                        cmd.Parameters["in_nCdperson"].Value = cdperson;
                        cmd.Parameters["in_sDiagnostico"].Value = d.codigo;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            return respuesta;
        }
        public string VALIDA_PREEXISTENCIA(string programa, string cdperson, string ramo)
        {
            string respuesta = "";
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand("dbaper.pkg_programas_ws.VALIDA_PRE_EXISTENCIA", con))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Programa", OracleDbType.Int32).Value = programa;
                    cmd.Parameters.Add("nIn_CdPerson", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("nInRamo", OracleDbType.Int32).Value = ramo;
                    cmd.Parameters.Add("sObjeto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        respuesta = dr[0].ToString();
                    }

                }
            }
            return respuesta;
        }
        public string VALIDA_RTS_RECETA(string cobertura, string cdperson)
        {
            string respuesta = "";
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand("WEB_PKG_FARMACIA.VALIDA_RTS_RECETA", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_COBERTURA", OracleDbType.Varchar2).Value = cobertura;
                    cmd.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("P_RESULT", OracleDbType.Varchar2, 1000).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    respuesta = cmd.Parameters["P_RESULT"].Value.ToString();
                }
            }
            return respuesta;
        }

        public List<Diagnostico> SELECT_CLIENTE_CRONICO_DIAG(string cdperson)
        {
            List<Diagnostico> lp = new List<Diagnostico>();
            int respuesta = 0;
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".SELECT_CLIENTE_CRONICO_DIAG", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("in_nCdperson", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("rOut_CLIENTE_DIAG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lp.Add(new Models.Diagnostico() { codigo = dr["DIAGNOSTICO"].ToString(), descripcion = dr["DESCRIPCION"].ToString() });
                    }
                }
            }
            return lp;
        }

        public int ANULAR_DIAGNOSTICO(string diag, string cdperson, string comentario)
        {
            List<Coberturas> lp = new List<Coberturas>();
            int respuesta = 0;
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".ANULAR_DIAGNOSTICO", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("in_nCdperson", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("in_sDiagnostico", OracleDbType.Varchar2).Value = diag;
                    cmd.Parameters.Add("in_sComentario", OracleDbType.Varchar2).Value = comentario;
                    cmd.Parameters.Add("out_sRespuesta", OracleDbType.Varchar2, 1000).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                }
            }
            return respuesta;
        }

        public int LiberarRegistro(string autorizacion, string prestador)
        {
            List<Coberturas> lp = new List<Coberturas>();
            int respuesta = 0;
            try
            {
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".LIBERAR_REG_ENC", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection.Open();
                        cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = autorizacion;
                        cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }

            return respuesta;
        }
        public string ValidarCobertura(string cobertura)
        {
            var resultado = "N";

            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".SELECT_COBERTURA", con))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_COBERTURA", OracleDbType.Varchar2).Value = cobertura;
                    cmd.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        resultado = dr["DESCRIPCION"].ToString();

                    }
                }
            }

            return resultado;

        }

        public int VALIDA_AFILIADO_COBERTURA(string prestador, string plastico, string programa, string cobertura, out string descripcion, out decimal tarifa, string esCapitado, string es_adicional, string prestadorPadre)
        {
            List<Coberturas> lp = new List<Coberturas>();
            int respuesta = 0;
            tarifa = 0;//20 * DateTime.Now.Second;
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".VALIDA_AFILIADO_COBERTURA", con))
                {
                    cmd.BindByName = true; ;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = plastico;
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = programa;
                    cmd.Parameters.Add("sIn_Cobertura", OracleDbType.Varchar2).Value = cobertura;
                    cmd.Parameters.Add("sIn_Prestador_Cob", OracleDbType.Varchar2).Value = prestadorPadre;
                    cmd.Parameters.Add("nOut_Tarifa", OracleDbType.Int64).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 1000).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();

                    if (cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString() != "null")

                        respuesta = Convert.ToInt32(cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString());

                    if (cmd.Parameters["nOut_Tarifa"].Value.ToString() != "null")
                        tarifa = Convert.ToDecimal(cmd.Parameters["nOut_Tarifa"].Value.ToString());
                    if (esCapitado == "S" && es_adicional == "N") //si es adicional debe mostrar el monto
                    {
                        tarifa = Convert.ToDecimal(0);
                    }



                    if (cmd.Parameters["sOut_Respuesta"].Value.ToString() != "null")
                        descripcion = cmd.Parameters["sOut_Respuesta"].Value.ToString();
                    else
                        descripcion = "";
                }
            }

            return respuesta;
        }

        public Resultado IngresaPrograma(string plastico, string prestador, string programa)
        {
            Resultado r = null;
            DataSet ds = new DataSet();
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".INGRESAR_PROGRAMA", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = plastico;
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = programa;

                    cmd.Parameters.Add("rOut_Afiliado", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("rOut_Condiciones", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = System.Data.ParameterDirection.Output;



                    cmd.Connection.Open();
                    var reader = cmd.ExecuteReader();
                    r = new Resultado();
                    r.CodigoRespuesta = cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString();
                    r.DescripcionRespuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();

                    while (reader.Read())
                    {
                        r.CodigoPDSS = validaResult(reader, "CODIGOPDSS");
                        r.CodigoPre = validaResult(reader, "CODIGOPRE");
                        r.TipoIdentificacion = validaResult(reader, "TIPO_IDENTIFICADOR");
                        r.Sexo = validaResult(reader, "SEXO");
                        r.Edad = validaResult(reader, "EDAD");
                        r.Identificacion = validaResult(reader, "IDENTIFICADOR");
                        r.NumeroPlastico = validaResult(reader, "NUM_PLA");
                        r.PrimerApellido = validaResult(reader, "PRIMER_APELLIDO");
                        r.PrimerNombre = validaResult(reader, "PRIMER_NOMBRE");
                        r.SegundoApellido = validaResult(reader, "SEGUNDO_APELLIDO");
                        r.SegundoNombre = validaResult(reader, "SEGUNDO_NOMBRE");
                        r.Pluripatologico = validaResult(reader, "Pluripatologico");
                    }

                    reader.NextResult();
                    while (reader.Read())
                    {
                        r.Preexistencias.Add(validaResult(reader, "DESCRIPCION"));
                    }

                    reader.NextResult();
                    while (reader.Read())
                    {
                        r.Programas.Add(new Programa()
                        {
                            CodigoPrograma = validaResult(reader, "PROGRAMA"),
                            DescripcionPrograma = validaResult(reader, "NOMBRE"),
                            FechaDesde = validaResult(reader, "FEC_DES"),
                            FechaHasta = validaResult(reader, "FEC_HAS"),
                            Estatus = validaResult(reader, "Estatus"),
                            Pluripatologico = validaResult(reader, "IND_PLURIPATOLOGICO")
                        });
                    }

                    cmd.Connection.Close();
                }
            }
            return r;
        }

        public int CREAR_RECLAMACIONPrograma(string nIn_Plastico, string nIn_Prestador, string nIn_Programa, string sIn_Origen, string rIn_Coberturas, string rIn_Frecuencias, string usuario, string Diagnostico, string diagnosticoPrincipal, string sIn_Telefono, out string reclamo, out string respuesta, string EsPluri, string esCapitado, List<Telemedicinas> telemedicinas, string tema, string aspecto, string coberturaEducativa, string prestadorPadre, string rIn_Precios)
        {
            int cod_Respuesta = 0;
            reclamo = "";
            respuesta = "";
            if (esCapitado == "N")//si no es capitado trabaja normalmente
            {
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".CREAR_RECLAMACION", con))
                    {
                        cmd.BindByName = true;
                        var NUM_AUTO = "";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection.Open();
                        cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = nIn_Plastico;
                        cmd.Parameters.Add("sIn_Telefono", OracleDbType.Varchar2).Value = sIn_Telefono;
                        cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = nIn_Prestador;
                        cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = nIn_Programa;
                        cmd.Parameters.Add("sIn_Origen", OracleDbType.Varchar2).Value = sIn_Origen;
                        cmd.Parameters.Add("rIn_Coberturas", OracleDbType.Varchar2).Value = rIn_Coberturas;
                        cmd.Parameters.Add("rIn_Frecuencias", OracleDbType.Varchar2).Value = rIn_Frecuencias;
                        cmd.Parameters.Add("sUsuario", OracleDbType.Varchar2).Value = usuario;
                        if (Diagnostico != null && Diagnostico != "0")
                            cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = Diagnostico;
                        else
                            cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = DBNull.Value;
                        if (prestadorPadre == "")
                        {
                            cmd.Parameters.Add("sIn_Prestador_Cob", OracleDbType.Varchar2).Value = DBNull.Value;

                        }
                        else
                        {
                            cmd.Parameters.Add("sIn_Prestador_Cob", OracleDbType.Varchar2).Value = prestadorPadre;
                        }


                        cmd.Parameters.Add("sOut_Reclamo", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("rOut_Coberturas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();
                        cod_Respuesta = Convert.ToInt32(cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString());
                        NUM_AUTO = cod_Respuesta.ToString();
                        respuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();
                        if (cod_Respuesta == 0)
                        {
                            reclamo = cmd.Parameters["sOut_Reclamo"].Value.ToString();
                            NUM_AUTO = reclamo;
                        }
                        else
                        {

                            return cod_Respuesta;
                        }

                        //INSERTANDO DEPENDE DE LA COBERTURA 

                        cmd.Parameters.Clear();
                        cmd.CommandText = pkgprogramas + ".CONSULTA_COBERTURA_AUTO_REG_EN";
                        cmd.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                        var dr = cmd.ExecuteReader();
                        var aplica = false;//validar  si aplica para el poner pendiente la reclamacion en estatus 501
                        var inserto = false;
                        while (dr.Read())
                        {
                            if (EsPluri == "S")
                            {
                                if (rIn_Coberturas.Contains(dr["CODIGO"].ToString()) && EsPluri == dr["IND_PLURI"].ToString())
                                {
                                    aplica = true;
                                    cmd.Parameters.Clear();
                                    cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                    cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                    cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                    cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = dr["CODIGO"].ToString();
                                    cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                    cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {


                                if (nIn_Programa == "61")
                                {
                                    //si es dialisis inserta un regirstro pendiente con cobertura 997480 (nefrologia)
                                    if (rIn_Coberturas.Contains(dr["CODIGO"].ToString()))
                                    {
                                        aplica = true;
                                        if (inserto == false)
                                        {
                                            cmd.Parameters.Clear();
                                            cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                            cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                            cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                            cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = "997480";
                                            cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                            cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                            cmd.ExecuteNonQuery();
                                            inserto = true;
                                        }
                                    }


                                }
                                else
                                {
                                    if (rIn_Coberturas.Contains(dr["CODIGO"].ToString()))
                                    {

                                        aplica = true;
                                        cmd.Parameters.Clear();
                                        cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                        cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                        cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                        cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = dr["CODIGO"].ToString();
                                        cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                        cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                        cmd.ExecuteNonQuery();
                                    }
                                }


                            }

                        }
                        //guardar seguimiento telefonico
                        if (rIn_Coberturas.Contains("9093279"))
                        {

                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_SEG_TEL";

                            cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                            cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                            cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = 9093279;
                            cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                            cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                            cmd.ExecuteNonQuery();
                        }

                        if (aplica)
                        {
                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".UPDATE_ESTATUS_RECLAMO";

                            cmd.Parameters.Add("P_ESTATUS", OracleDbType.Int64).Value = 501;
                            cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;

                            cmd.ExecuteNonQuery();
                        }
                        if (NUM_AUTO != "" && coberturaEducativa != "")
                        {
                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".GuardarActividadCobertura";
                            cmd.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                            cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = coberturaEducativa;
                            cmd.Parameters.Add("P_ASPECTO", OracleDbType.Varchar2).Value = aspecto;
                            cmd.Parameters.Add("P_TEMA", OracleDbType.Int64).Value = tema;
                            cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                            cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                            cmd.ExecuteNonQuery();
                        }

                        if (NUM_AUTO != "")
                        {
                            //insertar in la tabla de telemedicina
                            foreach (Telemedicinas t in telemedicinas)
                            {
                                if (t.telemedicina == "TELEMEDICINA")
                                {
                                    //inserta
                                    cmd.Parameters.Clear();
                                    cmd.CommandText = pkg + ".GUARDAR_TELEMEDICINA";

                                    var datos = NUM_AUTO.Split('-');
                                    var ano = datos[0];
                                    var ramo = datos[1];
                                    var secuancial = datos[2];

                                    cmd.BindByName = true;
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("P_ANO", OracleDbType.Int64).Value = ano;
                                    cmd.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = ramo;
                                    cmd.Parameters.Add("P_SECUENCIAL", OracleDbType.Int64).Value = secuancial;
                                    cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = t.cobertura;

                                    cmd.ExecuteNonQuery();

                                }
                            }

                        }



                    }
                }
            }
            else
            {
                //insertar en la nueva estructura para capitados
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".PRE_RECLAMACION", con))
                    {
                        cmd.BindByName = true;
                        var NUM_AUTO = "";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection.Open();
                        cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = nIn_Plastico;
                        cmd.Parameters.Add("sIn_Telefono", OracleDbType.Varchar2).Value = sIn_Telefono;
                        cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = nIn_Prestador;
                        cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = nIn_Programa;
                        cmd.Parameters.Add("sIn_Origen", OracleDbType.Varchar2).Value = sIn_Origen;
                        cmd.Parameters.Add("rIn_Coberturas", OracleDbType.Varchar2).Value = rIn_Coberturas;
                        cmd.Parameters.Add("rIn_Frecuencias", OracleDbType.Varchar2).Value = rIn_Frecuencias;
                        cmd.Parameters.Add("rIn_Precios", OracleDbType.Varchar2).Value = rIn_Precios;
                        cmd.Parameters.Add("sUsuario", OracleDbType.Varchar2).Value = usuario;
                        if (Diagnostico != null && Diagnostico != "0")
                        {
                            cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = Diagnostico;
                            cmd.Parameters.Add("sinDiagnosticoPrincipal", OracleDbType.Varchar2).Value = diagnosticoPrincipal;
                        }

                        else
                        {
                            cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = DBNull.Value;
                            cmd.Parameters.Add("sinDiagnosticoPrincipal", OracleDbType.Varchar2).Value = DBNull.Value;
                        }


                        cmd.Parameters.Add("sOut_Reclamo", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;

                        cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception e)
                        {

                            throw new Exception(e.Message);
                        }


                        cod_Respuesta = Convert.ToInt32(cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString());
                        NUM_AUTO = cod_Respuesta.ToString();
                        respuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();
                        ///cod_Respuesta = 0;
                        if (cod_Respuesta == 0)
                        {
                            reclamo = cmd.Parameters["sOut_Reclamo"].Value.ToString();
                            NUM_AUTO = reclamo;
                        }
                        //NUM_AUTO = "10";
                        //reclamo = "10";
                        //INSERTANDO DEPENDE DE LA COBERTURA 
                        if (nIn_Prestador == "8275980" || nIn_Prestador == "8276425")//PARA PRESTADORES CAPITADOS  
                        {
                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".CONSULTA_COBERTURA_CAP_REG_EN";
                            cmd.Parameters.Add("P_PROGRAMA", OracleDbType.Int64).Value = nIn_Programa;
                            cmd.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            var dr = cmd.ExecuteReader();
                            var aplica = false;//validar  si aplica para el poner pendiente la reclamacion en estatus 501
                            while (dr.Read())
                            {
                                if (EsPluri == "S")
                                {
                                    if (rIn_Coberturas.Contains(dr["COBERTURA"].ToString()) && EsPluri == dr["IND_PLURI"].ToString())
                                    {
                                        aplica = true;
                                        cmd.Parameters.Clear();
                                        cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                        cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                        cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                        cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = dr["COBERTURA"].ToString();
                                        cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                        cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                        cmd.ExecuteNonQuery();
                                    }

                                }
                                else
                                {
                                    if (rIn_Coberturas.Contains(dr["COBERTURA"].ToString()))
                                    {
                                        aplica = true;
                                        cmd.Parameters.Clear();
                                        cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                        cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                        cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                        cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = dr["COBERTURA"].ToString();
                                        cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                        cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                            }
                        }
                        else
                        {
                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".CONSULTA_COBERTURA_AUTO_REG_EN";
                            cmd.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            var dr = cmd.ExecuteReader();
                            var aplica = false;//validar  si aplica para el poner pendiente la reclamacion en estatus 501
                            while (dr.Read())
                            {
                                if (EsPluri == "S")
                                {
                                    if (rIn_Coberturas.Contains(dr["CODIGO"].ToString()) && EsPluri == dr["IND_PLURI"].ToString())
                                    {

                                        cmd.Parameters.Clear();
                                        cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                        cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                        cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                        cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = dr["CODIGO"].ToString();
                                        cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                        cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                        cmd.ExecuteNonQuery();
                                    }

                                }
                                else
                                {
                                    if (rIn_Coberturas.Contains(dr["CODIGO"].ToString()))
                                    {

                                        cmd.Parameters.Clear();
                                        cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_REG_ENC";

                                        cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                                        cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                                        cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = dr["CODIGO"].ToString();
                                        cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                                        cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                            }
                        }

                        //guardar seguimiento telefonico
                        if (rIn_Coberturas.Contains("9093279"))
                        {

                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".GUARDAR_TBL_AUTORI_SEG_TEL";

                            cmd.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = nIn_Plastico;
                            cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                            cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = 9093279;
                            cmd.Parameters.Add("P_IND_PLURI", OracleDbType.Varchar2).Value = EsPluri;
                            cmd.Parameters.Add("P_PRESTANDOR", OracleDbType.Varchar2).Value = nIn_Prestador;
                            cmd.ExecuteNonQuery();
                        }

                        /*
                        if (aplica)
                        {
                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".UPDATE_ESTATUS_RECLAMO";

                            cmd.Parameters.Add("P_ESTATUS", OracleDbType.Int64).Value = 501;
                            cmd.Parameters.Add("P_NUM_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;

                            cmd.ExecuteNonQuery();
                        }
                        */

                        if (NUM_AUTO != "" && coberturaEducativa != "")
                        {
                            cmd.Parameters.Clear();
                            cmd.CommandText = pkgprogramas + ".GuardarActividadCobertura";
                            cmd.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = NUM_AUTO;
                            cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = coberturaEducativa;
                            cmd.Parameters.Add("P_ASPECTO", OracleDbType.Varchar2).Value = aspecto;
                            cmd.Parameters.Add("P_TEMA", OracleDbType.Varchar2).Value = tema;
                            cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = nIn_Prestador;
                            cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                            cmd.ExecuteNonQuery();
                        }


                        if (NUM_AUTO != "")
                        {
                            //insertar in la tabla de telemedicina
                            foreach (Telemedicinas t in telemedicinas)
                            {
                                if (t.telemedicina == "TELEMEDICINA")
                                {
                                    //inserta
                                    cmd.Parameters.Clear();
                                    cmd.CommandText = pkg + ".GUARDAR_TELEMEDICINA";

                                    //var datos = NUM_AUTO.Split('-');
                                    //var ano = datos[0];
                                    //var ramo = datos[1];
                                    //var secuancial = datos[2];

                                    cmd.BindByName = true;
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("P_ANO", OracleDbType.Int64).Value = 0;
                                    cmd.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = 0;
                                    cmd.Parameters.Add("P_SECUENCIAL", OracleDbType.Int64).Value = NUM_AUTO;
                                    cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = t.cobertura;

                                    cmd.ExecuteNonQuery();

                                }
                            }

                        }



                    }
                }
            }
            return cod_Respuesta;
        }

        public returnCreaReclamacion CreaReclamacion(ParamCreaReclamacion param, string prestador, string sUsuario)
        {
            returnCreaReclamacion r = null;
            DataSet ds = new DataSet();
            string lCoberturas = "";
            string lFrecuencias = "";
            string lPrecio = "";

            foreach (var p in param.Cobertura)
            {
                if (lCoberturas == "")
                {
                    lCoberturas = p.codigoCobertura.ToString();
                    lFrecuencias = p.cantidad.ToString();
                    lPrecio = "0";
                }
                else
                {
                    lCoberturas += "," + p.codigoCobertura.ToString();
                    lFrecuencias += "," + p.cantidad.ToString();
                    lPrecio += "," + "0";
                }
            }

            var EsCapitado = "";
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd2 = new OracleCommand($"SELECT F_VALIDA_CONTRATO_ESP_LIMITE({prestador}) FROM DUAL", con))
                {
                    cmd2.CommandType = CommandType.Text;


                    cmd2.Connection.Open();
                    var dataread = cmd2.ExecuteReader();



                    while (dataread.Read())
                    {
                        EsCapitado = dataread[0].ToString();
                    }


                    cmd2.Connection.Close();


                }
            }

            if (EsCapitado == "OK")
            {
                //insertar en la nueva estructura para capitados
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".PRE_RECLAMACION", con))
                    {
                        cmd.BindByName = true;
                        var NUM_AUTO = "";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection.Open();
                        cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = param.Plastico;
                        cmd.Parameters.Add("sIn_Telefono", OracleDbType.Varchar2).Value = param.Telefono;
                        cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                        cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = DBNull.Value;
                        cmd.Parameters.Add("sIn_Origen", OracleDbType.Varchar2).Value = "WEBSERVICES";
                        cmd.Parameters.Add("rIn_Coberturas", OracleDbType.Varchar2).Value = lCoberturas;
                        cmd.Parameters.Add("rIn_Frecuencias", OracleDbType.Varchar2).Value = lFrecuencias;
                        cmd.Parameters.Add("rIn_Precios", OracleDbType.Varchar2).Value = lPrecio;
                        cmd.Parameters.Add("sUsuario", OracleDbType.Varchar2).Value = sUsuario;
                        //if (Diagnostico != null && Diagnostico != "0")
                        //{
                        //    cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = Diagnostico;
                        //    cmd.Parameters.Add("sinDiagnosticoPrincipal", OracleDbType.Varchar2).Value = diagnosticoPrincipal;
                        //}

                        //else
                        //{
                        cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = DBNull.Value;
                        cmd.Parameters.Add("sinDiagnosticoPrincipal", OracleDbType.Varchar2).Value = DBNull.Value;
                        //}


                        cmd.Parameters.Add("sOut_Reclamo", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;

                        cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception e)
                        {

                            throw new Exception(e.Message);
                        }


                        //var   cod_Respuesta = Convert.ToInt32(cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString());
                        //   NUM_AUTO = cod_Respuesta.ToString();
                        //var   respuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();
                        //   ///cod_Respuesta = 0;
                        //   if (cod_Respuesta == 0)
                        //   {
                        //       reclamo = cmd.Parameters["sOut_Reclamo"].Value.ToString();
                        //       NUM_AUTO = reclamo;
                        //   }
                        r = new returnCreaReclamacion();
                        r.CodigoRespuesta = cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString();
                        r.Reclamacion = cmd.Parameters["sOut_Reclamo"].Value.ToString();
                        r.DescripcionRespuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();

                        //if (r.CodigoRespuesta == "0")
                        //{
                        //    while (dataread.Read())
                        //    {
                        //        r.Cobertura.Add(new CoberturasProgramas() { cantidad = validaIntResult(dataread, "frecuencia"), codigoCobertura = validaIntResult(dataread, "cobertura") });
                        //    }
                        //}





                    }
                }
            }
            else
            {
                //Trabaja normal
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".CREAR_RECLAMACION", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = param.Plastico;
                        cmd.Parameters.Add("sIn_Telefono", OracleDbType.Varchar2).Value = param.Telefono;
                        cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                        cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = param.CodigoPrograma;
                        cmd.Parameters.Add("sIn_Origen", OracleDbType.Varchar2).Value = "WEBSERVICES";
                        cmd.Parameters.Add("rIn_Coberturas", OracleDbType.Varchar2).Value = lCoberturas;
                        cmd.Parameters.Add("rIn_Frecuencias", OracleDbType.Varchar2).Value = lFrecuencias;
                        cmd.Parameters.Add("sUsuario", OracleDbType.Varchar2).Value = sUsuario;

                        cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = System.Data.ParameterDirection.Output;
                        cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = System.Data.ParameterDirection.Output;
                        cmd.Parameters.Add("sOut_Reclamo", OracleDbType.Varchar2, 100).Direction = System.Data.ParameterDirection.Output;
                        cmd.Parameters.Add("rOut_Coberturas", OracleDbType.RefCursor).Direction = System.Data.ParameterDirection.Output;

                        cmd.Connection.Open();
                        var dataread = cmd.ExecuteReader();

                        r = new returnCreaReclamacion();
                        r.CodigoRespuesta = cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString();
                        r.Reclamacion = cmd.Parameters["sOut_Reclamo"].Value.ToString();
                        r.DescripcionRespuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();

                        if (r.CodigoRespuesta == "0")
                        {
                            while (dataread.Read())
                            {
                                r.Cobertura.Add(new CoberturasProgramas() { cantidad = validaIntResult(dataread, "frecuencia"), codigoCobertura = validaIntResult(dataread, "cobertura") });
                            }
                        }

                        cmd.Connection.Close();
                    }
                }
            }



            return r;
        }

        public List<Medicamentos> LISTA_MEDICAMENTOS(string prestador, string codigoPersona)
        {
            List<Medicamentos> lp = new List<Medicamentos>();
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand("web_pkg_farmacia.MEDICAMENTOS_PYP", con))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = codigoPersona;
                    //cmd.Parameters.Add("nIn_ramo", OracleDbType.Int64).Value = ramo;
                    cmd.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lp.Add(new Medicamentos()
                        {
                            ID = dr["MEDICAMENTO"].ToString(),
                            Descripcion = dr["DESCRIPCION"].ToString(),
                            Dosis = dr["DOSIS"].ToString(),
                            Tipo = dr["Tipo"].ToString(),
                            principiosActivo = dr["CODIGOS_PRINCIPIOS"].ToString().Replace("+", "")
                        });
                    }
                }
            }
            return lp;
        }

        public List<Farmacias> LISTA_FARMACIAS(string prestador)
        {
            List<Farmacias> lp = new List<Farmacias>();
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".FARMACIA_PRESTADOR", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                    // cmd.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = codigoPersona;
                    //cmd.Parameters.Add("nIn_ramo", OracleDbType.Int64).Value = ramo;
                    cmd.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lp.Add(new Farmacias()
                        {
                            ID = dr["FARMACIA_X_CAP"].ToString(),
                            Descripcion = dr["FARMACIA"].ToString()
                        });
                    }
                }
            }
            return lp;
        }

        public List<Coberturas> LISTA_COBERTURASPADRE(string prestador, string plastico, string prestador_cob)
        {
            List<Coberturas> lp = new List<Coberturas>();

            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".BUSCA_SUB_COBERTURAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = plastico;
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("nIn_Prestador_Cob", OracleDbType.Int64).Value = prestador_cob;
                    cmd.Parameters.Add("sOut_Coberturas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lp.Add(new Coberturas()
                        {
                            codigo = dr["COBERTURA"].ToString(),
                            descripcion = dr["DESCRIPCION"].ToString(),
                            Es_Adicional = "N",
                            servicio = dr["servicio"].ToString()
                        });
                    }
                }
            }
            return lp;
        }
        public List<Coberturas> LISTA_COBERTURAS(string prestador, string ramo, string programa, string cdperson)
        {
            List<Coberturas> lp = new List<Coberturas>();
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".LISTA_COBERTURAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = programa;
                    cmd.Parameters.Add("nIn_ramo", OracleDbType.Int64).Value = ramo;
                    cmd.Parameters.Add("nIn_CdPerson", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        var limi = "0";
                        if (dr["limite"].ToString() != "")
                        {
                            limi = dr["limite"].ToString();
                        }
                        lp.Add(new Coberturas()
                        {
                            codigo = dr["COBERTURA"].ToString(),
                            descripcion = dr["DESCRIPCION"].ToString(),
                            Es_Adicional = "N",
                            servicio = dr["servicio"].ToString(),
                            agrupador = dr["agrupador"].ToString(),
                            limite = limi

                        });
                    }
                }
            }
            return lp;
        }
        public List<Coberturas> LISTA_COBERTURASAdicionales(string prestador, string ramo, string programa, string cdperson) // lista para paliativos
        {
            List<Coberturas> lp = new List<Coberturas>();
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".LISTA_COB_CRONICO", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Cdperson", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = programa;
                    cmd.Parameters.Add("nIn_ramo", OracleDbType.Int64).Value = ramo;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        var limi = "0";
                        if (dr["limite"].ToString() != "")
                        {
                            limi = dr["limite"].ToString();
                        }
                        lp.Add(new Coberturas()
                        {
                            codigo = dr["COBERTURA"].ToString(),
                            descripcion = dr["DESCRIPCION"].ToString(),
                            Es_Adicional = "S",
                            servicio = dr["servicio"].ToString(),
                            agrupador = dr["agrupador"].ToString(),
                            limite = limi
                        });
                    }
                }
            }
            return lp;
        }

        public List<Programa> Programas(string prestador, string ramo, string Cdperson)
        {
            List<Programa> lp = new List<Programa>();

            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".PROGRAMAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Cdperson", OracleDbType.Int64).Value = Cdperson;
                    cmd.Parameters.Add("nIn_ramo", OracleDbType.Int64).Value = ramo;
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();
                    try
                    {
                        while (dr.Read())
                        {

                            if (dr["padre"].ToString() == "")
                            {
                                lp.Add(new Programa()
                                {
                                    CodigoPrograma = dr["PROGRAMA"].ToString(),
                                    DescripcionPrograma = dr["NOMBRE"].ToString()
                                });
                            }



                        }
                    }
                    catch (Exception)
                    {


                    }

                }
            }
            return lp;
        }

        public List<SelectListItem> ProgramasHijos(string prestador, string ramo, string Cdperson, string programa)
        {
            List<SelectListItem> lp = new List<SelectListItem>();

            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".PROGRAMAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Cdperson", OracleDbType.Int64).Value = Cdperson;
                    cmd.Parameters.Add("nIn_ramo", OracleDbType.Int64).Value = ramo;
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();
                    lp.Add(new SelectListItem()
                    {
                        Text = "Seleccione...",
                        Value = "0"
                    });
                    while (dr.Read())
                    {
                        if (dr["PADRE"].ToString() == programa)
                        {
                            lp.Add(new SelectListItem()
                            {
                                Value = dr["PROGRAMA"].ToString(),
                                Text = dr["NOMBRE"].ToString()
                            });
                        }

                    }
                }
            }
            return lp;
        }

        public returnListaCobertura ListaProgramas(string prestador)
        {
            returnListaCobertura rt = new returnListaCobertura();
            DataTable dt = new DataTable();
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".LISTA_PROGRAMAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("rOut_Programas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    var dr = cmd.ExecuteReader();
                    List<ListaCobertura> lc = new List<ListaCobertura>();
                    while (dr.Read())
                    {
                        lc.Add(new ListaCobertura()
                        {
                            Coberura = dr["COBERTURA"].ToString(),
                            NombreCobertura = dr["DESCRIPCION"].ToString(),
                            NombrePrograma = dr["NOMBRE"].ToString(),
                            NombreServicio = dr["DESC_SERVICIO"].ToString(),
                            NombreTipoCobertura = dr["DESC_TIP_COB"].ToString(),
                            Programa = dr["PROGRAMA"].ToString(),
                            Servicio = dr["SERVICIO"].ToString(),
                            Tarifa = Convert.ToDecimal(dr["TARIFA"]),
                            Tipocoberura = dr["TIPO_COBERTURA"].ToString()
                        });
                    }
                }
            }
            return rt;
        }
        //----------------------------------------------------------------------------------------------------------------

        private string getImage(string cedula)
        {
            string image = "";
            try
            {
                if (cedula.Length == 11)
                {
                    using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(oraConnSql))
                    {
                        using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("select imagen from dbo.FOTOS where MUN_CED = @MUN_CED and  SEQ_CED = @SEQ_CED and VER_CED = @VER_CED;", con))
                        {
                            cmd.Connection.Open();
                            cmd.Parameters.Add("@MUN_CED", SqlDbType.VarChar).Value = cedula.Substring(0, 3);
                            cmd.Parameters.Add("@SEQ_CED", SqlDbType.VarChar).Value = cedula.Substring(3, 7);
                            cmd.Parameters.Add("@VER_CED", SqlDbType.VarChar).Value = cedula.Substring(10, 1);

                            System.Data.SqlClient.SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                            {
                                byte[] i = (byte[])reader["imagen"];
                                image = Convert.ToBase64String(i);
                                // image = System.Text.ASCIIEncoding.ASCII.GetString(i);
                                //MemoryStream str = new MemoryStream();
                                //str.Write(i, 0, i.Length);

                                // System.Text.StringBuilder sb = new System.Text.StringBuilder();
                                // foreach (byte b in i)
                                //     sb.Append(b.ToString("X2"));

                                //string hexString = sb.ToString();
                                //  image = sb.ToString(); //System.Text.Encoding.Default.GetString((str.ToArray()));
                                //System.Drawing.Bitmap bit = new System.Drawing.Bitmap(str);
                                //image = System.Text.Encoding.UTF8.GetString(i);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

                return image;
            }

            return image;
        }

        public consultaReclamacion ConsultaReceta(string proveedor, string anio, string ramo, string secuencia, string tipo_prestador, string usuario, string nombreReclamante)
        {
            consultaReclamacion resultado = new consultaReclamacion();
            resultado.errCode = "0";
            resultado.errMsg = "";
            OracleDataReader rHeader = default(OracleDataReader);
            OracleDataReader rPluri = default(OracleDataReader);
            reclamacion header = new reclamacion();
            OracleDataReader rdetalle = default(OracleDataReader);
            List<detalle_reclamacion> detalle = new List<detalle_reclamacion>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    OracleCommand command = new OracleCommand(pkg + ".p_cosulta_reclamacion", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_codprod", OracleDbType.Int32).Value = proveedor;
                    command.Parameters.Add("p_ano", OracleDbType.Varchar2).Value = anio;
                    command.Parameters.Add("p_ramo", OracleDbType.Varchar2).Value = ramo;
                    command.Parameters.Add("P_reclamo", OracleDbType.Varchar2).Value = secuencia;
                    command.Parameters.Add("p_tipo", OracleDbType.Varchar2).Value = tipo_prestador;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("p_reg_detail", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_reg_heder", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    connection.Open();
                    command.ExecuteNonQuery();

                    rHeader = ((OracleRefCursor)command.Parameters["p_reg_heder"].Value).GetDataReader();
                    while ((rHeader.Read()))
                    {
                        header.afiliado = rHeader[0].ToString();
                        header.nombre_afiliado = rHeader[1].ToString();
                        header.edad = rHeader[2].ToString();
                        header.autorizacion = anio.ToString() + "-" + ramo.ToString() + "-" + secuencia.ToString();
                        if (rHeader[3].ToString() == "M") { header.sexo = "MASCULINO"; }
                        else { header.sexo = "FEMENINO"; }

                        if (rHeader[18].ToString() == "C") { header.desc_plan = "PREPAGO"; }
                        else if (rHeader[18].ToString() == "A") { header.desc_plan = "BASICO Y PREPAGO"; }
                        else { header.desc_plan = "BASICO"; }

                        header.tipo_afiliado = rHeader[4].ToString();
                        header.fecha = rHeader.GetDateTime(5);
                        header.cedula = rHeader[6].ToString();
                        header.parentesco = rHeader[7].ToString();
                        header.tipo_reclamante = rHeader[8].ToString();
                        header.remitente = rHeader[9].ToString();
                        header.nombre_remitente = rHeader[10].ToString();
                        header.diagnostico = rHeader[11].ToString();
                        header.desc_diagnostico = rHeader[12].ToString();
                        header.monto_reclamado = rHeader[13].ToString();
                        header.monto_pagado = rHeader[14].ToString();
                        header.monto_diferencia = rHeader[15].ToString();
                        header.session = rHeader[16].ToString();
                        header.estatus = rHeader[17].ToString();
                        header.tipo_plan = rHeader[18].ToString();
                        header.comentario = rHeader[19].ToString();
                        header.UserCrea = rHeader[24].ToString();
                        header.UserModif = rHeader[25].ToString();
                        header.nombre_reclamante = nombreReclamante;
                        resultado.programa = Convert.ToInt64(validaIntResult(rHeader, "programa"));

                        try
                        {
                            header.telefono_celular = rHeader[20].ToString();
                            header.telefono_casa = rHeader[21].ToString();
                            header.telefono_otros = rHeader[22].ToString();
                            header.fecha = rHeader.GetDateTime(23);
                            header.foto = getImage(rHeader[6].ToString());
                        }
                        catch { }
                    }
                    rHeader.Close();

                    rdetalle = ((OracleRefCursor)command.Parameters["p_reg_detail"].Value).GetDataReader();
                    while ((rdetalle.Read()))
                    {
                        detalle_reclamacion dr = new detalle_reclamacion();
                        dr.cobertura = rdetalle[0].ToString();
                        dr.descripcion = rdetalle[1].ToString();
                        dr.frecuencia = Convert.ToInt32(rdetalle[2].ToString());
                        dr.reclamado = Convert.ToDecimal(rdetalle[3].ToString());
                        dr.pagado = Convert.ToDecimal(rdetalle[4].ToString());
                        dr.diferencia = Convert.ToDecimal(rdetalle[5].ToString());
                        header.Medicamento = rdetalle["Medicamento"].ToString();
                        //dr.porciento = Convert.ToInt32(rdetalle[6].ToString());

                        dr.porciento = ProgramasHelpers.CalcularPorciento(dr.reclamado, dr.diferencia);


                        detalle.Add(dr);
                    }
                    rdetalle.Close();




                    OracleCommand commandPluri = new OracleCommand("DBAPER.PKG_PROGRAMAS_WS.CONSULTA_PLURIPATOLOGICO", connection);
                    commandPluri.CommandType = CommandType.StoredProcedure;
                    commandPluri.Parameters.Add("p_programa", OracleDbType.Int32).Value = resultado.programa;
                    commandPluri.Parameters.Add("p_reg_heder", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    // connection.Open();
                    commandPluri.ExecuteNonQuery();

                    rPluri = ((OracleRefCursor)commandPluri.Parameters["p_reg_heder"].Value).GetDataReader();
                    while ((rPluri.Read()))
                    {
                        header.Ind_PluriPatologico = rPluri["IND_PLURIPATOLOGICO"].ToString();
                    }
                    rPluri.Close();
                }



                resultado.Header = header;
                resultado.Detail = detalle;

                resultado.Header.monto_pagado = resultado.Detail.Sum(x => x.pagado).ToString();
                resultado.Header.monto_reclamado = resultado.Detail.Sum(x => x.reclamado).ToString();
                resultado.Header.monto_diferencia = resultado.Detail.Sum(x => x.diferencia).ToString();
            }
            catch (Exception e)
            {
                resultado.errCode = "99";
                resultado.errMsg = e.Message;
            }

            return resultado;
        }



        public consultaReclamacion ConsultaPreReclamacion(string proveedor, string secuencia, string tipo_prestador, string usuario, string nombreReclamante)
        {
            consultaReclamacion resultado = new consultaReclamacion();
            resultado.errCode = "0";
            resultado.errMsg = "";
            OracleDataReader rHeader = default(OracleDataReader);
            OracleDataReader rPluri = default(OracleDataReader);
            reclamacion header = new reclamacion();
            OracleDataReader rdetalle = default(OracleDataReader);
            List<detalle_reclamacion> detalle = new List<detalle_reclamacion>();


            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    OracleCommand command = new OracleCommand(pkg + ".p_consulta_PreReclamacion", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_codprod", OracleDbType.Int64).Value = Convert.ToInt64(proveedor);

                    command.Parameters.Add("P_reclamo", OracleDbType.Int64).Value = Convert.ToInt64(secuencia);
                    command.Parameters.Add("p_tipo", OracleDbType.Varchar2).Value = tipo_prestador;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("p_reg_detail", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_reg_heder", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    connection.Open();
                    command.ExecuteNonQuery();

                    rHeader = ((OracleRefCursor)command.Parameters["p_reg_heder"].Value).GetDataReader();
                    while ((rHeader.Read()))
                    {
                        header.afiliado = rHeader[0].ToString();
                        header.nombre_afiliado = rHeader[1].ToString();
                        header.edad = rHeader[2].ToString();
                        header.autorizacion = secuencia.ToString();
                        if (rHeader[3].ToString() == "M") { header.sexo = "MASCULINO"; }
                        else { header.sexo = "FEMENINO"; }

                        if (rHeader[18].ToString() == "C") { header.desc_plan = "PREPAGO"; }
                        else if (rHeader[18].ToString() == "A") { header.desc_plan = "BASICO Y PREPAGO"; }
                        else { header.desc_plan = "BASICO"; }

                        header.tipo_afiliado = rHeader[4].ToString();
                        header.fecha = rHeader.GetDateTime(5);
                        header.cedula = rHeader[6].ToString();
                        header.parentesco = rHeader[7].ToString();
                        header.tipo_reclamante = rHeader[8].ToString();
                        header.remitente = rHeader[9].ToString();
                        header.nombre_remitente = rHeader[10].ToString();
                        header.diagnostico = rHeader[11].ToString();
                        header.desc_diagnostico = rHeader[12].ToString();
                        header.monto_reclamado = rHeader[13].ToString();
                        header.monto_pagado = rHeader[14].ToString();
                        header.monto_diferencia = rHeader[15].ToString();
                        header.session = rHeader[16].ToString();
                        header.estatus = rHeader[17].ToString();
                        header.tipo_plan = rHeader[18].ToString();
                        header.comentario = rHeader[19].ToString();
                        header.UserCrea = rHeader[24].ToString();
                        header.UserModif = rHeader[25].ToString();
                        header.nombre_reclamante = nombreReclamante;
                        header.ind_capitado = "S";
                        header.tipo_consulta = rHeader["telemedicina"].ToString();
                        header.ind_telemedicina = rHeader["telemedicina"].ToString();
                        resultado.programa = Convert.ToInt64(validaIntResult(rHeader, "programa"));
                        resultado.diagnosticos = new List<Diagnosticos>();
                        var da = new Diagnosticos();
                        da.Codigo = rHeader[11].ToString();
                        da.Descripcion = rHeader[12].ToString();
                        resultado.diagnosticos.Add(da


                        );
                        try
                        {
                            header.telefono_celular = rHeader[20].ToString();
                            header.telefono_casa = rHeader[21].ToString();
                            header.telefono_otros = rHeader[22].ToString();
                            header.fecha = rHeader.GetDateTime(23);
                            header.foto = getImage(rHeader[6].ToString());
                        }
                        catch { }
                    }
                    rHeader.Close();

                    rdetalle = ((OracleRefCursor)command.Parameters["p_reg_detail"].Value).GetDataReader();
                    while ((rdetalle.Read()))
                    {
                        detalle_reclamacion dr = new detalle_reclamacion();
                        dr.cobertura = rdetalle[0].ToString();
                        dr.descripcion = rdetalle[1].ToString();
                        dr.frecuencia = Convert.ToInt32(rdetalle[2].ToString());
                        dr.reclamado = Convert.ToDecimal(rdetalle[3].ToString());
                        dr.pagado = Convert.ToDecimal(rdetalle[4].ToString());
                        dr.diferencia = Convert.ToDecimal(rdetalle[5].ToString());
                        header.Medicamento = rdetalle["Medicamento"].ToString();
                        dr.ind_telemedicina = rdetalle["ind_telemedicina"].ToString();
                        //dr.porciento = Convert.ToInt32(rdetalle[6].ToString());

                        dr.porciento = 0;//ProgramasHelpers.CalcularPorciento(dr.reclamado, dr.diferencia);


                        detalle.Add(dr);
                    }
                    rdetalle.Close();




                    OracleCommand commandPluri = new OracleCommand("DBAPER.PKG_PROGRAMAS_WS.CONSULTA_PLURIPATOLOGICO", connection);
                    commandPluri.CommandType = CommandType.StoredProcedure;
                    commandPluri.Parameters.Add("p_programa", OracleDbType.Int32).Value = resultado.programa;
                    commandPluri.Parameters.Add("p_reg_heder", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    // connection.Open();
                    commandPluri.ExecuteNonQuery();

                    rPluri = ((OracleRefCursor)commandPluri.Parameters["p_reg_heder"].Value).GetDataReader();
                    while ((rPluri.Read()))
                    {
                        header.Ind_PluriPatologico = rPluri["IND_PLURIPATOLOGICO"].ToString();
                    }
                    rPluri.Close();


                    if (header.nombre_afiliado == "")
                    {
                        OracleCommand datos = new OracleCommand("SELECT NOM_AFILIADO, NVL(a.CED_ACT, a.Cdideper) CEDULA,a.PARENTEZCO,a.edad, a.SEXO, a.TIP_AFI   FROM dbaper.INFOX_SESSION i, dbaper.V_AFILIADOS2 a WHERE    i.numsession =" + header.session + " and a.cdperson = i.cdperson   AND ROWNUM=1", connection);
                        datos.CommandType = CommandType.Text;
                        OracleDataReader rdatos = default(OracleDataReader);

                        rdatos = datos.ExecuteReader();
                        while ((rdatos.Read()))
                        {
                            header.nombre_afiliado = rdatos["NOM_AFILIADO"].ToString();
                            header.edad = rdatos["edad"].ToString();
                            header.autorizacion = secuencia.ToString();
                            if (rdatos["sexo"].ToString() == "M") { header.sexo = "MASCULINO"; }
                            else { header.sexo = "FEMENINO"; }

                            header.tipo_afiliado = rdatos["TIP_AFI"].ToString();

                            header.cedula = rdatos["CEDULA"].ToString();
                            header.parentesco = rdatos["PARENTEZCO"].ToString();

                        }
                        rdatos.Close();
                    }


                }



                resultado.Header = header;
                resultado.Detail = detalle;

                resultado.Header.monto_pagado = resultado.Detail.Sum(x => x.pagado).ToString();
                resultado.Header.monto_reclamado = resultado.Detail.Sum(x => x.reclamado).ToString();
                resultado.Header.monto_diferencia = resultado.Detail.Sum(x => x.diferencia).ToString();
            }
            catch (Exception e)
            {
                resultado.errCode = "99";
                resultado.errMsg = e.Message;
            }

            return resultado;
        }

        public consultaReclamacion ConsultaReclamacion(string proveedor, string anio, string ramo, string secuencia, string tipo_prestador, string usuario, string nombreReclamante)
        {
            consultaReclamacion resultado = new consultaReclamacion();
            resultado.errCode = "0";
            resultado.errMsg = "";
            OracleDataReader rHeader = default(OracleDataReader);
            OracleDataReader rPluri = default(OracleDataReader);
            reclamacion header = new reclamacion();
            OracleDataReader rdetalle = default(OracleDataReader);
            List<detalle_reclamacion> detalle = new List<detalle_reclamacion>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    OracleCommand command = new OracleCommand(pkg + ".p_cosulta_reclamacion", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_codprod", OracleDbType.Int32).Value = proveedor;
                    command.Parameters.Add("p_ano", OracleDbType.Varchar2).Value = anio;
                    command.Parameters.Add("p_ramo", OracleDbType.Varchar2).Value = ramo;
                    command.Parameters.Add("P_reclamo", OracleDbType.Varchar2).Value = secuencia;
                    command.Parameters.Add("p_tipo", OracleDbType.Varchar2).Value = tipo_prestador;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("p_reg_detail", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_reg_heder", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    connection.Open();
                    command.ExecuteNonQuery();


                    rHeader = ((OracleRefCursor)command.Parameters["p_reg_heder"].Value).GetDataReader();

                    while ((rHeader.Read()))
                    {
                        header.afiliado = rHeader[0].ToString();
                        header.nombre_afiliado = rHeader[1].ToString();
                        header.edad = rHeader[2].ToString();
                        header.autorizacion = anio.ToString() + "-" + ramo.ToString() + "-" + secuencia.ToString();
                        if (rHeader[3].ToString() == "M") { header.sexo = "MASCULINO"; }
                        else { header.sexo = "FEMENINO"; }

                        if (rHeader[18].ToString() == "C") { header.desc_plan = "PREPAGO"; }
                        else if (rHeader[18].ToString() == "A") { header.desc_plan = "BASICO Y PREPAGO"; }
                        else { header.desc_plan = "BASICO"; }

                        header.tipo_afiliado = rHeader[4].ToString();
                        header.fecha = rHeader.GetDateTime(5);
                        header.cedula = rHeader[6].ToString();
                        header.parentesco = rHeader[7].ToString();
                        header.tipo_reclamante = rHeader[8].ToString();
                        header.remitente = rHeader[9].ToString();
                        header.nombre_remitente = rHeader[10].ToString();
                        header.diagnostico = rHeader[11].ToString();
                        header.desc_diagnostico = rHeader[12].ToString();
                        header.monto_reclamado = rHeader[13].ToString();
                        header.monto_pagado = rHeader[14].ToString();
                        header.monto_diferencia = rHeader[15].ToString();
                        header.session = rHeader[16].ToString();
                        header.estatus = rHeader[17].ToString();
                        header.tipo_plan = rHeader[18].ToString();
                        header.comentario = rHeader[19].ToString();
                        header.UserCrea = rHeader[24].ToString();
                        header.UserModif = rHeader[25].ToString();
                        header.nombre_reclamante = nombreReclamante;
                        header.ind_capitado = "N";
                        header.tipo_consulta = rHeader["TIPO_CONSULTA"].ToString();

                        resultado.programa = Convert.ToInt64(validaIntResult(rHeader, "programa"));

                        try
                        {
                            header.telefono_celular = rHeader[20].ToString();
                            header.telefono_casa = rHeader[21].ToString();
                            header.telefono_otros = rHeader[22].ToString();
                            header.fecha = rHeader.GetDateTime(23);
                            header.foto = getImage(rHeader[6].ToString());
                        }
                        catch { }
                    }
                    rHeader.Close();

                    rdetalle = ((OracleRefCursor)command.Parameters["p_reg_detail"].Value).GetDataReader();
                    while ((rdetalle.Read()))
                    {
                        detalle_reclamacion dr = new detalle_reclamacion();
                        dr.cobertura = rdetalle[0].ToString();
                        dr.descripcion = rdetalle[1].ToString();
                        dr.frecuencia = Convert.ToInt32(rdetalle[2].ToString());
                        dr.reclamado = Convert.ToDecimal(rdetalle[3].ToString());
                        dr.pagado = Convert.ToDecimal(rdetalle[4].ToString());
                        dr.diferencia = Convert.ToDecimal(rdetalle[5].ToString());
                        header.Medicamento = rdetalle["Medicamento"].ToString();
                        dr.ind_telemedicina = rdetalle["ind_telemedicina"].ToString();
                        //dr.porciento = Convert.ToInt32(rdetalle[6].ToString());
                        dr.ind_reclamo_sub_contratado = Convert.ToInt32(rdetalle["ind_subReclamo"].ToString());
                        if (dr.ind_reclamo_sub_contratado > 0)
                        {
                            dr.reclamado = dr.pagado;
                            header.monto_reclamado = header.monto_pagado;
                        }
                        dr.porciento = ProgramasHelpers.CalcularPorciento(dr.reclamado, dr.diferencia);


                        detalle.Add(dr);
                    }
                    rdetalle.Close();




                    OracleCommand commandPluri = new OracleCommand("DBAPER.PKG_PROGRAMAS_WS.CONSULTA_PLURIPATOLOGICO", connection);
                    commandPluri.CommandType = CommandType.StoredProcedure;
                    commandPluri.Parameters.Add("p_programa", OracleDbType.Int32).Value = resultado.programa;
                    commandPluri.Parameters.Add("p_reg_heder", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    // connection.Open();
                    commandPluri.ExecuteNonQuery();

                    rPluri = ((OracleRefCursor)commandPluri.Parameters["p_reg_heder"].Value).GetDataReader();
                    while ((rPluri.Read()))
                    {
                        header.Ind_PluriPatologico = rPluri["IND_PLURIPATOLOGICO"].ToString();
                    }
                    rPluri.Close();
                }



                resultado.Header = header;
                resultado.Detail = detalle;

                resultado.Header.monto_pagado = resultado.Detail.Sum(x => x.pagado).ToString();
                resultado.Header.monto_reclamado = resultado.Detail.Sum(x => x.reclamado).ToString();
                resultado.Header.monto_diferencia = resultado.Detail.Sum(x => x.diferencia).ToString();
            }
            catch (Exception e)
            {
                resultado.errCode = "99";
                resultado.errMsg = e.Message;

            }

            return resultado;
        }

        public List<Diagnosticos> LISTA_DIGNOSTICO_RECL(string ANIO, string RAMO, string secuencial)
        {
            List<Diagnosticos> info = new List<Diagnosticos>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".LISTA_DIGNOSTICO_RECL", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_ANO", OracleDbType.Int64).Value = ANIO;
                    command.Parameters.Add("P_RECLAMO", OracleDbType.Int64).Value = secuencial;
                    command.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = RAMO;
                    command.Parameters.Add("P_DIAG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        info.Add(new Models.Diagnosticos() { Codigo = reader["CODIGO"].ToString(), Descripcion = reader["DESCRIPCION"].ToString() });

                    }
                }
            }
            catch (Exception e)
            {
                var error = e.Message;
            }
            return info;
        }
        public List<Diagnosticos> LISTA_DIGNOSTICO_PRE_RECL(string secuencial)
        {
            List<Diagnosticos> info = new List<Diagnosticos>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".LISTA_DIGNOSTICO_PRE_RECL", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("P_RECLAMO", OracleDbType.Int64).Value = secuencial;

                    command.Parameters.Add("P_DIAG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        info.Add(new Models.Diagnosticos() { Codigo = reader["CODIGO"].ToString(), Descripcion = reader["DESCRIPCION"].ToString() });

                    }
                }
            }
            catch
            {
            }
            return info;
        }
        public validacionCobertura validaDiagnostico(string psession, string diagnostico)
        {

            validacionCobertura info = new validacionCobertura();
            info.errCode = "0";
            info.errMsg = "";

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".valida_diagnostico", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_numsession", OracleDbType.Varchar2).Value = psession;
                    command.Parameters.Add("p_diagnostico", OracleDbType.Varchar2).Value = diagnostico.Trim().ToUpper();
                    command.Parameters.Add("P_RESUL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader[0].ToString() != "00")
                        {
                            info.errCode = "07";
                        }
                        info.errMsg = reader[1].ToString();
                    }
                }
            }
            catch (Exception e)
            {
                info.errCode = "99";
                info.errMsg = e.Message;
            }
            return info;
        }

        public validacionCobertura validaDiagnosticoPlastico(string Plastico, string diagnostico)
        {

            validacionCobertura info = new validacionCobertura();
            info.errCode = "0";
            info.errMsg = "";

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkgprogramas + ".valida_diagnostico", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("SIn_Diagnostico", OracleDbType.Varchar2).Value = diagnostico.Trim().ToUpper();
                    command.Parameters.Add("SIn_Plastico", OracleDbType.Varchar2).Value = Plastico;
                    command.Parameters.Add("sOut_Resultado", OracleDbType.Varchar2, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("sOut_descripcion", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    info.errCode = command.Parameters["sOut_Resultado"].Value.ToString();
                    info.errMsg = command.Parameters["sOut_descripcion"].Value.ToString();
                }
            }
            catch (Exception e)
            {
                info.errCode = "99";
                info.errMsg = e.Message;
            }
            return info;
        }

        public Boolean insertaTelefonos(string psession, string tel1, string tel2, string tel3)
        {

            try
            {

                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmdt = new OracleCommand(pkg + ".p_captura_tel", conn))
                    {
                        cmdt.CommandType = CommandType.StoredProcedure;
                        cmdt.Parameters.Add("p_numsession", OracleDbType.Varchar2).Value = psession;
                        cmdt.Parameters.Add("p_tel_casa", OracleDbType.Varchar2).Value = tel1;
                        cmdt.Parameters.Add("p_tel_cel", OracleDbType.Varchar2).Value = "";
                        cmdt.Parameters.Add("p_tel_otro", OracleDbType.Varchar2).Value = "";
                        conn.Open();
                        cmdt.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
            }
            return true;
        }

        public autorizacion procesa_autorizacion(ParametrosAutorizacion collection)
        {

            autorizacion auto = new autorizacion();
            validacionCobertura rVD = new validacionCobertura();
            rVD = validaDiagnostico(collection.Session.ToString(), collection.diagnostico);
            string num_tel = "0";

            if (collection.tel1 != "")
                num_tel = collection.tel1.Replace("-", "").Replace("(", "").Replace(")", "").Replace("(", "").Replace(" ", "");
            else if (collection.tel2 != "")
                num_tel = collection.tel2.Replace("-", "");
            else if (collection.tel3 != "")
                num_tel = collection.tel3.Replace("-", "");

            if (rVD.errCode != "0")
            {
                auto.errCode = "80";
                auto.errMsg = rVD.errMsg;
                auto.codigo_autorizacion = "0";
                auto.total_reclamado = 0;
                auto.total_pagado = 0;
                auto.Total_diferencia = 0;
                return auto;
            }

            insertaTelefonos(collection.Session.ToString(), num_tel, collection.tel2, collection.tel3);

            DateTime beginDate = DateTime.Now;

            detalleCobertura detalle = new detalleCobertura();
            OracleDataReader r2 = default(OracleDataReader);
            OracleDataReader dr8 = default(OracleDataReader);

            auto.errCode = "0";
            auto.errMsg = "";
            try
            {
                var EsCapitado = "";
                var validarCapitado = "N";
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd2 = new OracleCommand($"SELECT F_VALIDA_CONTRATO_ESP_LIMITE({collection.Remitente}) mensaje, F_CONTRATO_ESP_LIMITE({collection.Remitente}) FROM DUAL", con))
                    {
                        cmd2.CommandType = CommandType.Text;


                        cmd2.Connection.Open();
                        var dataread = cmd2.ExecuteReader();



                        while (dataread.Read())
                        {
                            EsCapitado = dataread[0].ToString();
                            validarCapitado = dataread[1].ToString();
                        }


                        cmd2.Connection.Close();


                    }
                }
                var Plastico = "";
                var sUsuario = "";
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd2 = new OracleCommand($"select USUARIO_WS,NUM_PLA from INFOX_SESSION where numsession={collection.Session}", con))
                    {
                        cmd2.CommandType = CommandType.Text;


                        cmd2.Connection.Open();
                        var dataread = cmd2.ExecuteReader();



                        while (dataread.Read())
                        {
                            sUsuario = dataread["USUARIO_WS"].ToString();
                            Plastico = dataread["NUM_PLA"].ToString();
                        }


                        cmd2.Connection.Close();


                    }
                }


                if (EsCapitado == "OK" && validarCapitado == "S")
                {
                    //insertar en la nueva estructura para capitados
                    using (OracleConnection con = new OracleConnection(oraConn))
                    {
                        using (OracleCommand cmd = new OracleCommand(pkgprogramas + ".PRE_RECLAMACION", con))
                        {
                            cmd.BindByName = true;
                            var NUM_AUTO = "";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Connection.Open();
                            cmd.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = Plastico;
                            cmd.Parameters.Add("sIn_Telefono", OracleDbType.Varchar2).Value = num_tel;
                            cmd.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = collection.Remitente;
                            cmd.Parameters.Add("nIn_Programa", OracleDbType.Int64).Value = DBNull.Value;
                            cmd.Parameters.Add("sIn_Origen", OracleDbType.Varchar2).Value = "WEB";
                            cmd.Parameters.Add("rIn_Coberturas", OracleDbType.Varchar2).Value = collection.ListaCoberturas;
                            cmd.Parameters.Add("rIn_Frecuencias", OracleDbType.Varchar2).Value = collection.ListaFrecuencias;
                            cmd.Parameters.Add("rIn_Precios", OracleDbType.Varchar2).Value = "";
                            cmd.Parameters.Add("sUsuario", OracleDbType.Varchar2).Value = sUsuario;
                            //if (Diagnostico != null && Diagnostico != "0")
                            //{
                            //    cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = Diagnostico;
                            //    cmd.Parameters.Add("sinDiagnosticoPrincipal", OracleDbType.Varchar2).Value = diagnosticoPrincipal;
                            //}

                            //else
                            //{
                            cmd.Parameters.Add("sIn_Diagnostico", OracleDbType.Varchar2).Value = DBNull.Value;
                            cmd.Parameters.Add("sinDiagnosticoPrincipal", OracleDbType.Varchar2).Value = DBNull.Value;
                            //}


                            cmd.Parameters.Add("sOut_Reclamo", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;

                            cmd.Parameters.Add("nOut_Codigo_Respuesta", OracleDbType.Int64).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add("sOut_Respuesta", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
                            try
                            {
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception e)
                            {

                                throw new Exception(e.Message);
                            }


                            var cod_Respuesta = Convert.ToInt32(cmd.Parameters["nOut_Codigo_Respuesta"].Value.ToString());
                            //   NUM_AUTO = cod_Respuesta.ToString();
                            var respuesta = cmd.Parameters["sOut_Respuesta"].Value.ToString();
                            ///cod_Respuesta = 0;
                            if (cod_Respuesta == 0)
                            {
                                auto.codigo_autorizacion = cmd.Parameters["sOut_Reclamo"].Value.ToString();
                                auto.total_reclamado = (Decimal)0;
                                auto.total_pagado = (Decimal)0;
                                auto.Total_diferencia = (Decimal)0;
                                auto.errMsg = "done";
                            }
                            else
                            {
                                auto.errCode = "06";
                                auto.errMsg = cmd.Parameters["sOut_Respuesta"].Value.ToString();
                                auto.codigo_autorizacion = "0";
                                auto.total_reclamado = 0;
                                auto.total_pagado = 0;
                                auto.Total_diferencia = 0;
                            }



                        }
                    }
                }
                else
                {


                    using (OracleConnection conn = new OracleConnection(oraConn))
                    {

                        using (OracleCommand cmd = new OracleCommand(pkg + ".Procesa_reclamacion", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.BindByName = true;
                            cmd.Parameters.Add("p_numsession", OracleDbType.Varchar2).Value = collection.Session;
                            cmd.Parameters.Add("p_tip_pla_afi", OracleDbType.Varchar2).Value = collection.TipoPlanAfiliado;

                            cmd.Parameters.Add("P_CUR_COBERTURA", OracleDbType.Varchar2).Value = collection.ListaCoberturas.Replace(";", ",");
                            cmd.Parameters.Add("P_CUR_frec", OracleDbType.Varchar2).Value = collection.ListaFrecuencias.Replace(";", ",");

                            cmd.Parameters.Add("p_tipo_remitente", OracleDbType.Varchar2).Value = collection.TipoRemitente;
                            cmd.Parameters.Add("p_remitente", OracleDbType.Varchar2).Value = collection.Remitente;
                            cmd.Parameters.Add("p_desc_remitente", OracleDbType.Varchar2).Value = collection.NombreRemitente;
                            cmd.Parameters.Add("P_origen", OracleDbType.Varchar2).Value = "WEB";
                            cmd.Parameters.Add("p_reg_reclamo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add("P_RESUL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add("v_telefono", OracleDbType.Int64).Value = num_tel;
                            conn.Open();

                            cmd.ExecuteNonQuery();

                            r2 = ((OracleRefCursor)cmd.Parameters["P_RESUL"].Value).GetDataReader();
                            while (r2.Read())
                            {
                                if (r2[":B1"].ToString() == "00")
                                {
                                    auto.codigo_autorizacion = r2[":B2"].ToString();
                                    auto.total_reclamado = (Decimal)r2[":B4"];
                                    auto.total_pagado = (Decimal)r2[":B5"];
                                    auto.Total_diferencia = (Decimal)r2[":B3"];
                                    auto.errMsg = "done";
                                }
                                else
                                {
                                    auto.errCode = "06";
                                    auto.errMsg = r2[":B1"].ToString();
                                    auto.codigo_autorizacion = "0";
                                    auto.total_reclamado = 0;
                                    auto.total_pagado = 0;
                                    auto.Total_diferencia = 0;
                                }
                            }
                            r2.Close();
                            if (auto.errMsg == "done")
                            {
                                //insertar in la tabla de telemedicina
                                foreach (Telemedicinas t in collection.Telemedicinaslist)
                                {
                                    if (t.telemedicina == "TELEMEDICINA")
                                    {
                                        //inserta
                                        cmd.Parameters.Clear();
                                        cmd.CommandText = pkg + ".GUARDAR_TELEMEDICINA";

                                        var datos = auto.codigo_autorizacion.Split('-');
                                        var ano = datos[0];
                                        var ramo = datos[1];
                                        var secuancial = datos[2];

                                        cmd.BindByName = true;
                                        cmd.CommandType = CommandType.StoredProcedure;
                                        cmd.Parameters.Add("P_ANO", OracleDbType.Int64).Value = ano;
                                        cmd.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = ramo;
                                        cmd.Parameters.Add("P_SECUENCIAL", OracleDbType.Int64).Value = secuancial;
                                        cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = t.cobertura;

                                        cmd.ExecuteNonQuery();

                                    }
                                }

                            }

                        }
                    }



                    DateTime endDate = DateTime.Now;
                    TimeSpan ts = endDate - beginDate;
                    int differenceInDays = ts.Seconds;

                    auto.errMsg = auto.errMsg;
                }

            }
            catch (Exception e)
            {
                auto.errCode = "99";
                auto.errMsg = e.Message;
                auto.codigo_autorizacion = "0";
                auto.total_reclamado = 0;
                auto.total_pagado = 0;
                auto.Total_diferencia = 0;
            }
            return auto;
        }

        public Afiliado validaAfiliado(string afiliado, string prestador, string tipo, string usuario)
        {
            Afiliado info = new Afiliado();
            info.errCode = "0";
            info.errMsg = "";
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(pkg + ".VALIDA_AFILIADO", connection))
                    {
                        command.BindByName = true;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("p_afiliado", OracleDbType.Varchar2).Value = afiliado;
                        command.Parameters.Add("p_codprod", OracleDbType.Varchar2).Value = prestador;
                        command.Parameters.Add("p_tipo", OracleDbType.Varchar2).Value = tipo;
                        command.Parameters.Add("P_usuario", OracleDbType.Varchar2).Value = usuario;
                        command.Parameters.Add("p_detalle", OracleDbType.Varchar2).Value = "S";
                        command.Parameters.Add("P_reg_header", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        OracleDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            if (reader[2].ToString() != "00")
                            {
                                if (reader[2].ToString() == "04")
                                    throw new ArgumentException("Este prestador no esta dentro de su red.");
                                else if (reader[2].ToString() == "05")
                                    throw new ArgumentException("Este afiliado aun no puede ser evaluado nuevamente por este prestador.");
                                else
                                    throw new ArgumentException("Afiliado sin derecho al servicio");
                            }

                            info.errMsg = reader[2].ToString();
                            info.tipo_plan = reader[3].ToString();
                            info.session = reader[4].ToString();
                            info.nombre_afiliado = reader[5].ToString();

                            if (reader[0].ToString() == "1")
                            {
                                info.cedula = reader[6].ToString();
                                try
                                {
                                    info.foto = getImage(info.cedula);
                                    //   info.foto = MasterClass.fotoPA.getFoto(reader[6].ToString());
                                }
                                catch
                                {
                                    info.foto = "";
                                }
                            }
                            else
                            {
                                info.cedula = reader[1].ToString();
                                info.foto = "";// MasterClass.fotoPA.getFoto("00000000000");
                            }

                            info.parentesco = reader[7].ToString();
                            info.edad = reader[8].ToString();
                            if (reader[9].ToString() == "M")
                            {
                                info.sexo = "MASCULINO";
                            }
                            else { info.sexo = "FEMENINO"; }
                            info.tipo_afiliado = reader[10].ToString();
                            if (reader[3].ToString() == "C") { info.desc_plan = "PREPAGO"; }
                            else if (reader[3].ToString() == "A") { info.desc_plan = "BASICO Y PREPAGO"; }
                            else { info.desc_plan = "BASICO"; }
                            info.fecha_ingreso = reader[11].ToString();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                info.errCode = "99";
                info.errMsg = e.Message;
            }
            return info;
        }


        public List<PrestadorPadre> BuscarPrestadorPadre(string plastico, string prestador)
        {
            var resultado = new List<PrestadorPadre>();
            try
            {

                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkgprogramas + ".BUSCA_PRESTADOR_AFILIADO ", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("nIn_Plastico", OracleDbType.Int64).Value = plastico;
                    command.Parameters.Add("nIn_Prestador", OracleDbType.Int64).Value = prestador;
                    command.Parameters.Add("sOut_Prestadores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        resultado.Add(new PrestadorPadre()
                        {
                            Id = reader["PRESTADOR"].ToString(),
                            Prestador = reader["DESCRIPCION"].ToString()
                        });
                    }
                }
            }
            catch (Exception e)
            {
                return resultado;
            }
            return resultado;
        }
        public string BuscaPlastico(string Identificacion)
        {
            string plastico = "0";
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".P_DatosIdentificadorAfiliado", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_Identificacion", OracleDbType.Varchar2).Value = Identificacion.ToUpper();
                    command.Parameters.Add("P_UnPlastico", OracleDbType.Int64).Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();
                    plastico = command.Parameters["P_UnPlastico"].Value.ToString();
                }
            }
            catch (Exception)
            {
                plastico = "0";
            }

            return plastico;
        }

        public Usuarios Usuario(string Usuario)
        {
            Usuarios usuario = new Models.Usuarios();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".P_USUARIO", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = Usuario.ToUpper();
                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        usuario.tipo = reader["TIPO_PRESTADOR"].ToString();
                        usuario.nombre_proveedor = reader["NOMBRE_PRESTADOR"].ToString();
                        usuario.prestador = reader["CODIGO_PRESTADOR"].ToString();
                        usuario.tipo_print = reader["TIPO_IMPRESORA"].ToString();
                        usuario.CambiaEmpresa = reader["CAMBIA_EMPRESA"].ToString();
                        usuario.rol = reader["role"].ToString();
                        usuario.Telemedicina = reader["Telemedicina"].ToString();
                        usuario.Seg_Telefonico = reader["Seg_Telefonico"].ToString();
                        usuario.paliativo = reader["paliativo"].ToString();
                        usuario.requiere_reclamacion = reader["IND_REQ_RECLAMACION"].ToString();
                        usuario.pre_factura = reader["IND_PREFACTURA"].ToString();
                        usuario.act_educativa = reader["IND_ACT_EDU"].ToString();
                        usuario.requiere_reg_enc = reader["IND_REQ_REC_ENC_RECETA"].ToString();
                        usuario.cambia_precio = reader["IND_PRECIO"].ToString();
                        usuario.restricciones_rec_enc = reader["IND_RESTRICCION_REC_ENC"].ToString();
                        usuario.validaPrograma = reader["valida_Programa"].ToString();

                    }
                }
            }
            catch (Exception e)
            {
                //return "99";
            }

            return usuario;
        }
        public String validaPassUsuario(string Usuario, string Password)
        {
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".p_login2", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = Usuario.ToUpper();
                    command.Parameters.Add("p_clave", OracleDbType.Varchar2).Value = Password;
                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        return reader[0].ToString().ToUpper();
                    }
                }
            }
            catch (Exception e)
            {
                return "99";
            }
            return "99";
        }

        public Usuarios login(string Usuario, string Password)
        {
            Usuarios resultado = new Usuarios();
            resultado.errCode = "0";
            resultado.errMsg = "";
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".p_login2", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = Usuario;
                    command.Parameters.Add("p_clave", OracleDbType.Varchar2).Value = Password;
                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader[0].ToString().ToUpper() == "OK")
                        {
                            resultado.errCode = "00";
                            resultado.errMsg = reader[0].ToString();
                            resultado.prestador = reader[1].ToString();
                            resultado.tipo = reader[2].ToString();
                            resultado.plan = reader[3].ToString();
                            resultado.nombre_proveedor = reader[4].ToString();
                            resultado.tipo_print = reader[5].ToString();
                            resultado.rol = reader[7].ToString();
                            resultado.CambiaEmpresa = reader[10].ToString();
                            resultado.usuarioID = Usuario.ToUpper();
                            resultado.paliativo = reader["IND_PALIATIVO"].ToString();
                            resultado.requiere_reclamacion = reader["IND_REQ_RECLAMACION"].ToString();
                            resultado.pre_factura = reader["IND_PREFACTURA"].ToString();
                            resultado.act_educativa = reader["IND_ACT_EDU"].ToString();
                            resultado.requiere_reg_enc = reader["IND_REQ_REC_ENC_Receta"].ToString();
                            resultado.cambia_precio = reader["IND_PRECIO"].ToString();
                            resultado.restricciones_rec_enc = reader["IND_RESTRICCION_REC_ENC"].ToString();
                            resultado.validaPrograma = reader["VALIDA_PROGRAMA"].ToString();
                            resultado.ind_doble_auth = reader["IND_DOBLE_AUTH"].ToString();
                            resultado.email = reader["email"].ToString();
                            // resultado.Seg_Telefonico = reader["IND_SEG_TEL"].ToString();
                        }
                        else
                        {
                            resultado.errCode = "01";
                            resultado.errMsg = reader[0].ToString();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                resultado.errCode = "99";
                resultado.errMsg = e.Message;
            }
            return resultado;
        }

        public String cambiar_pass(Credenciales param, string Usuario)
        {
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".cambiar_pass", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = Usuario.ToUpper();
                    command.Parameters.Add("p_clave_ant", OracleDbType.Varchar2).Value = param.passActual;
                    command.Parameters.Add("p_clave_new", OracleDbType.Varchar2).Value = param.passNuevo;
                    command.Parameters.Add("p_result", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.ExecuteNonQuery();

                    return command.Parameters["p_result"].Value.ToString();
                }
            }
            catch (Exception)
            {
                return "99";
            }
        }

        public String olvido_pass(Credenciales param)
        {
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".olvido_pass", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = param.usuario.ToUpper();
                    command.Parameters.Add("p_clave_new", OracleDbType.Varchar2).Value = param.passNuevo;
                    command.Parameters.Add("p_result", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.ExecuteNonQuery();

                    return command.Parameters["p_result"].Value.ToString();
                }
            }
            catch (Exception)
            {
                return "99";
            }
        }

        public string agregaUsuario(Usuarios collection)
        {
            string resultado = "";
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".P_CREA_USUARIO", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = collection.usuarioID.ToUpper();
                    command.Parameters.Add("P_CLAVE", OracleDbType.Varchar2).Value = collection.contrasena;
                    command.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2).Value = collection.nombre;
                    command.Parameters.Add("P_SUCURSAL", OracleDbType.Varchar2).Value = collection.sucursal;
                    command.Parameters.Add("P_CODIGO_PRESTADOR", OracleDbType.Varchar2).Value = collection.prestador;
                    command.Parameters.Add("P_ROLE", OracleDbType.Varchar2).Value = collection.rol;
                    command.Parameters.Add("P_TIPO_IMPRESORA", OracleDbType.Varchar2).Value = collection.impresora;
                    command.Parameters.Add("P_EMAIL", OracleDbType.Varchar2).Value = collection.email;
                    command.Parameters.Add("P_IDENTIFICACION", OracleDbType.Varchar2).Value = collection.identificacion.Replace('-', ' ').Trim();
                    command.Parameters.Add("P_RESUL", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.ExecuteNonQuery();
                    resultado = command.Parameters["P_RESUL"].Value.ToString();
                }
            }
            catch (Exception e)
            {
                resultado = e.Message.ToString();
            }
            return resultado;
        }

        public string editUsuario(Usuarios collection)
        {
            string resultado = "";
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".P_MODIFICA_USUARIO", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = collection.usuarioID.ToUpper();
                    command.Parameters.Add("p_NOMBRE", OracleDbType.Varchar2).Value = collection.nombre;
                    command.Parameters.Add("P_SUCURSAL", OracleDbType.Varchar2).Value = collection.sucursal;
                    command.Parameters.Add("P_ROLE", OracleDbType.Varchar2).Value = collection.rol;
                    command.Parameters.Add("P_EMAIL", OracleDbType.Varchar2).Value = collection.email;
                    command.Parameters.Add("P_IDENTIFICACION", OracleDbType.Varchar2).Value = collection.identificacion.Replace('-', ' ').Trim();
                    command.Parameters.Add("p_TIPO_IMPRESORA", OracleDbType.Varchar2).Value = collection.impresora;

                    if (collection.contrasena != null && collection.contrasena.Trim() != "")
                        command.Parameters.Add("P_CLAVE", OracleDbType.Varchar2).Value = collection.contrasena;
                    else
                        command.Parameters.Add("P_CLAVE", OracleDbType.Varchar2).Value = DBNull.Value;

                    command.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = collection.estatus;
                    command.Parameters.Add("p_resul", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;
                    command.ExecuteNonQuery();
                    resultado = command.Parameters["p_resul"].Value.ToString();
                }

            }
            catch (Exception e)
            {
                resultado = e.Message.ToString();
            }
            return resultado;
        }
        public List<Usuarios> ListaUsuarios(string proveedor)
        {
            List<Usuarios> resultado = new List<Usuarios>();

            using (OracleConnection connection = new OracleConnection(oraConn))
            {

                connection.Open();

                OracleCommand command = new OracleCommand(pkg + ".p_lista_usuario", connection);
                command.BindByName = true;
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("p_CODIGO_PRESTADOR", OracleDbType.Varchar2).Value = proveedor;
                command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {

                    resultado.Add(new Models.Usuarios()
                    {
                        usuarioID = reader["usuario"].ToString(),
                        nombre = reader["nombre"].ToString(),
                        sucursal = reader["sucursal"].ToString(),
                        rol = reader["role"].ToString(),
                        impresora = reader["tipo_impresora"].ToString(),
                        estatus = reader["estatus"].ToString(),
                        codigo = reader["codigo"].ToString(),
                        identificacion = reader["identificacion"].ToString(),
                        email= reader["email"].ToString()
                    });
                }
            }

            return resultado;
        }

        public List<SelectListItem> ListUsuarios(string proveedor)
        {
            List<SelectListItem> resultado = new List<SelectListItem>();

            using (OracleConnection connection = new OracleConnection(oraConn))
            {

                connection.Open();

                OracleCommand command = new OracleCommand(pkg + ".p_lista_usuario", connection);
                command.BindByName = true;
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("p_CODIGO_PRESTADOR", OracleDbType.Varchar2).Value = proveedor;
                command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleDataReader reader = command.ExecuteReader();

                resultado.Add(new SelectListItem()
                {
                    Value = "T",
                    Text = "Todos"
                });

                while (reader.Read())
                {
                    resultado.Add(new SelectListItem()
                    {
                        Value = reader["usuario"].ToString(),
                        Text = reader["nombre"].ToString()
                    });
                }
            }

            return resultado;
        }
        public List<SelectListItem> ListPeriodos(string proveedor)
        {
            List<SelectListItem> resultado = new List<SelectListItem>();

            using (OracleConnection connection = new OracleConnection(oraConn))
            {

                connection.Open();

                OracleCommand command = new OracleCommand(pkgprogramas + ".BuscarPeridoByPrestador", connection);
                command.BindByName = true;
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("p_prestador", OracleDbType.Varchar2).Value = proveedor;
                command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleDataReader reader = command.ExecuteReader();

                resultado.Add(new SelectListItem()
                {
                    Value = "0",
                    Text = "Seleccione periodo."
                });

                while (reader.Read())
                {
                    resultado.Add(new SelectListItem()
                    {
                        Value = reader["periodo"].ToString(),
                        Text = reader["periodo"].ToString()
                    });
                }
            }

            return resultado;
        }

        public List<SelectListItem> GetPrestadores()
        {
            List<SelectListItem> listPrestadores = new List<SelectListItem>();

            using (OracleConnection connection = new OracleConnection(oraConn))
            {

                connection.Open();
                OracleCommand cmd = new OracleCommand("select p.codigo_prestador,p.codigo_prestador || ' - ' || p.nombre_comercial nombre,p.nombre_comercial from ws_prestadores p where p.estado = 'ACTIVO' ORDER BY LTRIM(RTRIM(nombre_comercial)) ASC", connection);
                cmd.BindByName = true;
                cmd.CommandType = CommandType.Text;
                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    listPrestadores.Add(new SelectListItem()
                    {
                        Value = reader["codigo_prestador"].ToString(),
                        Text = reader["nombre"].ToString()
                    });
                }
            }


            return listPrestadores;
        }

        public bool UpdateUsuarioPrestador(string prestador, string sucursal, string usuario, string prestadorM)
        {
            bool b = true;
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    using (OracleCommand cmd = new OracleCommand("update ws_usuarios_prestadores s set s.codigo_prestador = " + prestador + ",s.sucursal = null where s.codigo_prestador = " + prestadorM + " and upper(s.usuario) = '" + usuario.ToUpper() + "'"))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.Text;
                        cmd.Connection = connection;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                b = false;
            }

            return b;
        }

        public List<Usuarios> getInfoUsuario(string proveedor, string vusuario)
        {
            List<Usuarios> lusr = new List<Usuarios>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand cmd = new OracleCommand(pkg + ".p_datos_usuario", connection);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_CODIGO_PRESTADOR", OracleDbType.Varchar2).Value = proveedor;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = vusuario;
                    cmd.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();

                    OracleDataReader r2 = default(OracleDataReader);
                    r2 = ((OracleRefCursor)cmd.Parameters["p_resul"].Value).GetDataReader();
                    while ((r2.Read()))
                    {
                        lusr.Add(new Usuarios()
                        {
                            usuarioID = r2[0].ToString().ToUpper(),
                            nombre = r2[1].ToString(),
                            sucursal = r2[2].ToString(),
                            rol = r2[3].ToString(),
                            tipo_print = r2[4].ToString(),
                            estatus = r2[5].ToString()
                        }
                        );
                    }
                    r2.Close();

                }
            }
            catch (Exception e)
            {

            }
            return lusr;
        }

        public List<SelectListItem> listado_de_objetos_roles(string prestador)
        {
            List<SelectListItem> listRoles = new List<SelectListItem>();
            try
            {
                listRoles.Add(new SelectListItem() { Value = "Administrador", Text = "Administrador" });
                listRoles.Add(new SelectListItem() { Value = "Autorizador", Text = "Autorizador" });
                listRoles.Add(new SelectListItem() { Value = "AsignarProgramas", Text = "Asignar Programas" });
                listRoles.Add(new SelectListItem() { Value = "RegistroEncuentro", Text = "Registros de encuentros" });
                //listRoles.Add(new SelectListItem() { Value = "AutorizadorPalic", Text = "Autorizador Palic" });
                listRoles.Add(new SelectListItem() { Value = "ConsultaReceta", Text = "Consulta Receta" });

                if (prestador == "8279666")
                {
                    listRoles.Add(new SelectListItem() { Value = "Medico", Text = "Medico" });
                    listRoles.Add(new SelectListItem() { Value = "Enfermeria", Text = "Enfermeria" });
                    listRoles.Add(new SelectListItem() { Value = "Psicologo", Text = "Psicólogo" });
                    listRoles.Add(new SelectListItem() { Value = "TabajadorSocial", Text = "Trabajador Social" });
                    listRoles.Add(new SelectListItem() { Value = "ConsejeroEspiritual", Text = "Consejero Espiritual" });
                }

                //listRoles.Add(new SelectListItem() { Value = "AdministradorPalic", Text = "Administrador Palic" });
                //listRoles.Add(new SelectListItem() { Value = "SeguimientoTel", Text = "Seguimiento Telefónico" });
                //listRoles.Add(new SelectListItem() { Value = "Consultas", Text = "Consultas Palic" });

            }
            catch (Exception e)
            {
            }
            return listRoles;
        }

        public string editUsuario(string vusuario, string nombre_usuario, string sucursal, string rol, string impresora, string estatus, string clave)
        {
            string resultado = "";
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand cmd = new OracleCommand(pkg + ".P_MODIFICA_USUARIO", connection);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = vusuario;
                    cmd.Parameters.Add("p_NOMBRE", OracleDbType.Varchar2).Value = nombre_usuario;
                    cmd.Parameters.Add("P_SUCURSAL", OracleDbType.Varchar2).Value = sucursal;
                    cmd.Parameters.Add("P_ROLE", OracleDbType.Varchar2).Value = rol;
                    cmd.Parameters.Add("p_TIPO_IMPRESORA", OracleDbType.Varchar2).Value = impresora;

                    if (clave != null && clave.Trim() != "")
                        cmd.Parameters.Add("P_CLAVE", OracleDbType.Varchar2).Value = clave;
                    else
                        cmd.Parameters.Add("P_CLAVE", OracleDbType.Varchar2).Value = DBNull.Value;

                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                    cmd.Parameters.Add("p_resul", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    resultado = cmd.Parameters["p_resul"].Value.ToString();
                }

            }
            catch (Exception e)
            {
                resultado = e.Message.ToString();
            }
            return resultado;
        }

        public List<SelectListItem> ListaSucursales(string proveedor)
        {
            List<SelectListItem> resultado = new List<SelectListItem>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand cmd = new OracleCommand(pkg + ".p_lista_sucursales", connection);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_CODIGO_PRESTADOR", OracleDbType.Varchar2).Value = proveedor;
                    cmd.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        resultado.Add(new SelectListItem()
                        {
                            Value = reader[0].ToString(),
                            Text = reader[1].ToString()
                        });
                    }
                }

            }
            catch
            {

            }
            return resultado;
        }

        public List<AfiliadoReclamacion> listaConsultaAfiliado(string proveedor)
        {

            List<AfiliadoReclamacion> recs = new List<AfiliadoReclamacion>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".BuscarAfiliadosByPrestador", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.Add("p_prestador", OracleDbType.Varchar2).Value = proveedor;
                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    //var result = new DataTable();
                    //result.Load(reader);
                    // int cuenta = 1;
                    while (reader.Read())
                    {
                        var existe = false;
                        AfiliadoReclamacion newR = new AfiliadoReclamacion();
                        //if (cuenta == 3805)
                        //{
                        //    var a = 1;
                        //}
                        foreach (AfiliadoReclamacion r in recs)
                        {
                            if (r.Cedula.Trim() == "'" + reader["CDIDEPER"].ToString().Trim())
                            {
                                existe = true;
                            }

                        }
                        newR.Codigo = reader["CODIGO"].ToString();
                        newR.Nombre = reader["AFILIADO"].ToString();
                        newR.Programa = reader["PROGRAMA"].ToString();
                        newR.Sexo = reader["SEXO"].ToString();
                        newR.cdperson = reader["CDPERSON"].ToString();
                        newR.Fecha_Inicio = Convert.ToDateTime(reader["FECHA_INI"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(3).ToString("dd /MM/yyyy");
                        try
                        {
                            newR.Fecha_Reclamacion = Convert.ToDateTime(reader["FEC_ULT_RECLAMACION"].ToString()).ToString("dd /MM/yyyy"); //reader.GetDateTime(4).ToString("dd /MM/yyyy");
                        }
                        catch (Exception)
                        {

                            newR.Fecha_Reclamacion = "";
                        }

                        newR.Edad = reader["EDAD"].ToString();
                        newR.Cedula = "'" + reader["CDIDEPER"].ToString();
                        newR.Periodo = reader["PERIODO"].ToString();
                        newR.cant_act_edu = reader["cant_act_edu"].ToString();
                        if (existe == false)
                        {
                            recs.Add(newR);
                        }
                        // cuenta++;
                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }
        public List<ReclamacionCobertura> listaConsultaCobertura(DateTime fecha_desde, DateTime fecha_hasta, string proveedor)
        {

            List<ReclamacionCobertura> recs = new List<ReclamacionCobertura>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".plista_reclamosCobertura", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_fec_desde", OracleDbType.Varchar2).Value = fecha_desde.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_fec_hasta", OracleDbType.Varchar2).Value = fecha_hasta.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_codprod", OracleDbType.Int32).Value = proveedor;




                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        ReclamacionCobertura newR = new ReclamacionCobertura();
                        newR.afiliado = reader["afiliado"].ToString();
                        newR.autorizacion = reader["reclamo"].ToString();
                        newR.cdperson = reader["cdperson"].ToString();
                        newR.Nombre = reader["nombre_Afiliado"].ToString();
                        newR.fecha = reader.GetDateTime(4).ToString("dd/MM/yyyy");
                        newR.cobertura = reader["cobertura"].ToString();
                        newR.estatus = reader["cod_ESTATUS"].ToString();
                        newR.descripcion_estatus = reader["ESTATUS"].ToString();
                        newR.UserCrea = reader["usu_ing"].ToString();
                        newR.nombreUser = reader["nom_usuario"].ToString();
                        newR.ind_telemedicina = reader["Telemedicina"].ToString();
                        newR.monto = reader["mon_aut"].ToString();
                        if (newR.ind_telemedicina == null || newR.ind_telemedicina == "0")
                        {
                            newR.Telemedicina = "";
                        }
                        else
                        {
                            newR.Telemedicina = "TELEMEDICINA";
                            if (newR.estatus == "501")//|| newR.estatus == "50"
                            {
                                newR.descripcion_estatus = "REGISTRO DE ENCUENTRO";

                            }
                        }
                        //if (newR.ind_capitado == "S")
                        //{
                        //    newR.autorizacion = newR.secuencial;
                        //}
                        //else
                        //{
                        //    newR.autorizacion = newR.anio + "-" + newR.ramo + "-" + newR.secuencial;
                        //}

                        //newR.Nombre = reader["Nombre"].ToString();
                        //if (!reader.IsDBNull(8))
                        //{
                        //    newR.UserCrea = reader[8].ToString();
                        //}
                        //else
                        //{
                        //    newR.UserCrea = "";
                        //}

                        //if ((reader.FieldCount > 8) && (!reader.IsDBNull(9)))
                        //{
                        //    newR.nombreUser = reader[9].ToString();
                        //}
                        //else
                        //{
                        //    newR.nombreUser = "";
                        //}


                        recs.Add(newR);
                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }

        public List<Reclamacion> listaConsulta(DateTime fecha_desde, DateTime fecha_hasta, string proveedor, string usuario, decimal numrad)
        {

            List<Reclamacion> recs = new List<Reclamacion>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".plista_reclamos", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_fec_desde", OracleDbType.Varchar2).Value = fecha_desde.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_fec_hasta", OracleDbType.Varchar2).Value = fecha_hasta.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_codprod", OracleDbType.Int32).Value = proveedor;

                    if (numrad > 0)
                    {
                        command.Parameters.Add("p_reclam", OracleDbType.Int32).Value = numrad;
                    }
                    else
                    {
                        command.Parameters.Add("p_reclam", OracleDbType.Int32).Value = DBNull.Value;
                    }

                    command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Reclamacion newR = new Reclamacion();
                        newR.afiliado = reader[0].ToString();
                        newR.anio = reader[1].ToString();
                        newR.ramo = reader[2].ToString();
                        newR.secuencial = reader[3].ToString();
                        newR.fecha = reader.GetDateTime(4).ToString("dd/MM/yyyy");
                        newR.monto_autorizado = Convert.ToDecimal(reader[5]).ToString("n2");
                        newR.estatus = reader[6].ToString();
                        newR.descripcion_estatus = reader[7].ToString();
                        newR.ind_capitado = reader["IND_CAPITADO"].ToString();
                        newR.ind_telemedicina = reader["TELEMEDICINA"].ToString();
                        newR.Programa = reader["PROGRAMA"].ToString();
                        newR.UserActualiza = reader["USA_U_ACT"].ToString();
                        newR.dentagrama = reader["dentagrama"].ToString();
                        if (newR.dentagrama == "0")
                        {
                            newR.dentagrama = "";
                        }
                        if (newR.ind_telemedicina == "0")
                        {
                            newR.Telemedicina = "";
                        }
                        else
                        {
                            newR.Telemedicina = "TELEMEDICINA";
                            if (newR.estatus == "501")//|| newR.estatus == "50"
                            {
                                newR.descripcion_estatus = "REGISTRO DE ENCUENTRO";

                            }
                        }
                        if (newR.ind_capitado == "S")
                        {
                            newR.autorizacion = newR.secuencial;
                        }
                        else
                        {
                            newR.autorizacion = newR.anio + "-" + newR.ramo + "-" + newR.secuencial;
                        }

                        newR.Nombre = reader["Nombre"].ToString();
                        if (!reader.IsDBNull(8))
                        {
                            newR.UserCrea = reader[8].ToString();
                        }
                        else
                        {
                            newR.UserCrea = "";
                        }

                        if ((reader.FieldCount > 8) && (!reader.IsDBNull(9)))
                        {
                            newR.nombreUser = reader[9].ToString();
                        }
                        else
                        {
                            newR.nombreUser = "";
                        }


                        recs.Add(newR);
                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }

        public List<Receta> listaReceta(DateTime fecha_desde, DateTime fecha_hasta, string proveedor)
        {

            List<Receta> recs = new List<Receta>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("DBAPER.WEB_PKG_FARMACIA.SELECT_RECETAS", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_fec_desde", OracleDbType.Varchar2).Value = fecha_desde.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_fec_hasta", OracleDbType.Varchar2).Value = fecha_hasta.ToString("dd-MM-yyyy");
                    command.Parameters.Add("P_PRESTADOR", OracleDbType.Int32).Value = proveedor;


                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Receta newR = new Receta();
                        newR.Afiliado = reader["NOMBRE"].ToString();
                        newR.ID = Convert.ToInt32(reader["ID_RECETA"].ToString());
                        newR.CodigoPrograma = reader["CODPROGRAMA"].ToString();
                        newR.Programa = reader["PROGRAMA"].ToString();
                        newR.Cedula = reader["CEDULA"].ToString();
                        newR.Plastico = reader["CARNET"].ToString();
                        newR.CAP = reader["CAP"].ToString();
                        newR.NSS = reader["NSS"].ToString();
                        newR.fecha_nacimiento = reader["FEC_NAC"].ToString();
                        newR.Fecha = DateTime.Parse(reader["FEC_RECETA"].ToString()).ToString("dd-MM-yyyy");
                        newR.Estatus = reader["ESTATUS"].ToString();
                        newR.Cod_estatus = reader["COD_ESTATUS"].ToString();
                        newR.Fecha_inicio = DateTime.Parse(reader["FEC_INI"].ToString()).ToString("dd-MM-yyyy");
                        newR.Fecha_Fin = DateTime.Parse(reader["FEC_FIN"].ToString()).ToString("dd-MM-yyyy");
                        newR.Cedula = reader["CED_ACT"].ToString();
                        newR.Usuario = reader["USUARIO"].ToString();
                        newR.Usuario_actualiza = reader["usuario_actualiza"].ToString();

                        recs.Add(newR);
                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }

        public List<DatosPaliativo> listaDatosPaliativos(string empleador, string prestador)
        {

            List<DatosPaliativo> recs = new List<DatosPaliativo>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".DATOS_PALIATIVOS", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("nIn_cod_empleador", OracleDbType.Int32).Value = empleador;

                    command.Parameters.Add("p_prestador", OracleDbType.Int32).Value = prestador;


                    command.Parameters.Add("rOut_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        DatosPaliativo newR = new DatosPaliativo();
                        newR.Afiliado = reader["AFILIADO"].ToString();
                        newR.Sexo = reader["SEXO"].ToString();
                        newR.Programa = reader["PROGRAMA"].ToString();
                        newR.Cedula = reader["CDIDEPER"].ToString();
                        newR.CDPerson = reader["CDPERSON"].ToString();
                        newR.Hospitalizado = reader["hospitalizado"].ToString();
                        newR.Empleador = reader["Empleador"].ToString();

                        if (reader["fecha_fallecimiento"].ToString() != "")
                        {
                            newR.FechaFallecimiento = DateTime.Parse(reader["fecha_fallecimiento"].ToString()).ToString("dd-MM-yyyy");
                        }
                        else
                        {
                            newR.FechaFallecimiento = "";
                        }


                        recs.Add(newR);
                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }

        public EstadisticasPaliativo estadisticasPaliativos(string prestador)
        {
            EstadisticasPaliativo newR = new EstadisticasPaliativo();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".Estadisticas_paliativos", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_prestador", OracleDbType.Int32).Value = prestador;
                    command.Parameters.Add("rOut_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();


                    while (reader.Read())
                    {
                        newR.evaluados = reader["evaluados"].ToString();
                        newR.activos = reader["activos"].ToString();
                        newR.ambulatorios = reader["ambulatorios"].ToString();
                        newR.domiciliarios = reader["domiciliarios"].ToString();
                        newR.hospitalizados = reader["hospitalizados"].ToString();
                        newR.pasivos = reader["pasivos"].ToString();
                        newR.fallecidos = reader["fallecidos"].ToString();
                        newR.potenciales = reader["potenciales"].ToString();
                        newR.inactivos = reader["inactivos"].ToString();
                        newR.prestador = reader["prestador"].ToString();

                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return newR;
        }

        public Receta GetReceta(string ID_RECETA, string plastico)
        {


            Receta newR = new Receta();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("DBAPER.WEB_PKG_FARMACIA.SELECT_RECETAS_ID", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int32).Value = ID_RECETA;
                    command.Parameters.Add("P_NUM_PLA", OracleDbType.Int32).Value = plastico;

                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {

                        newR.Afiliado = reader["NOMBRE"].ToString();
                        newR.ID = Convert.ToInt32(reader["ID_RECETA"].ToString());
                        newR.CodigoPrograma = reader["CODPROGRAMA"].ToString();
                        newR.Programa = reader["PROGRAMA"].ToString();
                        newR.Cedula = reader["CEDULA"].ToString();
                        newR.Plastico = reader["CARNET"].ToString();
                        newR.CAP = reader["CAP"].ToString();
                        newR.NSS = reader["NSS"].ToString();
                        newR.fecha_nacimiento = reader["FEC_NAC"].ToString();
                        newR.Fecha = reader["FEC_RECETA"].ToString();
                        newR.Fecha_inicio = reader["FEC_INI"].ToString();
                        newR.Fecha_Fin = reader["FEC_FIN"].ToString();

                        newR.Fecha_creacion = reader["FECHACREACION"].ToString();
                        newR.Prestador = reader["PRESTADOR"].ToString();
                        newR.Usuario_Farmacia = reader["USUARIO_FARMACIA"].ToString();
                        newR.comentario = reader["comentario"].ToString();

                        newR.Cod_estatus = reader["Cod_estatus"].ToString();
                        newR.Estatus = reader["ESTATUS"].ToString();
                        newR.periodo = reader["PERIODO"].ToString();
                    }
                    command.Parameters.Clear();
                    command.CommandText = "DBAPER.WEB_PKG_FARMACIA.SELECT_RECETAS_D";
                    command.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int32).Value = ID_RECETA;

                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    newR.Detalle = new List<RecetaDetalle>();

                    OracleDataReader reader2 = command.ExecuteReader();
                    while (reader2.Read())
                    {
                        RecetaDetalle r = new RecetaDetalle();
                        r.Dia = Convert.ToInt32(reader2["dias"].ToString());
                        r.MedicamentoId = Convert.ToInt32(reader2["codigo"].ToString());
                        r.MedicamentoNombre = reader2["medicamento"].ToString();
                        r.Frecuencia = reader2["frecuencia"].ToString();
                        r.Dosis = Convert.ToInt32(reader2["dosis"].ToString());
                        r.UsoContinuo = reader2["USO_CONTINUO"].ToString();
                        r.UsoContinuoDesc = reader2["USO_CONTINUODESC"].ToString();
                        r.FrecuenciaDesc = reader2["FrecuenciaDESC"].ToString();
                        r.Fecha_vigencia = reader2["FECHA"].ToString();
                        r.Tipo = reader2["TIPO"].ToString();
                        newR.Detalle.Add(r);
                    }

                }
            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return newR;
        }

        public List<Receta> GetReceta2(string ID_RECETA)
        {
            List<Receta> newR = new List<Receta>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("DBAPER.WEB_PKG_FARMACIA.SELECT_RECETAS_ID2", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int32).Value = ID_RECETA;
                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        newR.Add(new Receta()
                        {
                            Afiliado = reader["NOMBRE"].ToString(),
                            ID = Convert.ToInt32(reader["ID_RECETA"].ToString()),
                            CodigoPrograma = reader["CODPROGRAMA"].ToString(),
                            Programa = reader["PROGRAMA"].ToString(),
                            Cedula = reader["CEDULA"].ToString(),
                            Plastico = reader["CARNET"].ToString(),
                            CAP = reader["CAP"].ToString(),
                            NSS = reader["NSS"].ToString(),
                            fecha_nacimiento = reader["FEC_NAC"].ToString(),
                            Fecha = reader["FEC_RECETA"].ToString(),
                            Fecha_inicio = reader["FEC_INI"].ToString(),
                            Fecha_Fin = reader["FEC_FIN"].ToString(),
                            Usuario = reader["usuario"].ToString(),
                            comentario = reader["comentario"].ToString(),
                            edad = reader["EDAD"].ToString(),
                            Detalle = SELECT_RECETAS_D(connection, reader["ID_RECETA"].ToString())
                        });
                    }
                    //command.Parameters.Clear();

                    if (newR.Count > 0)
                    {
                        newR[0].Fecha_Fin = newR[newR.Count - 1].Fecha_Fin;
                        for (var y = 1; y <= newR.Count - 1; y++)
                        {
                            newR[y] = newR[0];
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return newR;
        }

        public List<RecetaDetalle> SELECT_RECETAS_D(OracleConnection con, string ID_RECETA)
        {
            List<RecetaDetalle> r2 = new List<RecetaDetalle>();
            try
            {
                using (OracleCommand cmd2 = new OracleCommand())
                {
                    cmd2.CommandText = "DBAPER.WEB_PKG_FARMACIA.SELECT_RECETAS_D";
                    cmd2.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int32).Value = ID_RECETA;
                    cmd2.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd2.CommandType = CommandType.StoredProcedure;

                    cmd2.Connection = con;
                    OracleDataReader reader3 = cmd2.ExecuteReader();
                    while (reader3.Read())
                    {
                        RecetaDetalle r = new RecetaDetalle();
                        r.Dia = Convert.ToInt32(reader3["dias"].ToString());
                        r.MedicamentoId = Convert.ToInt32(reader3["codigo"].ToString());
                        r.MedicamentoNombre = reader3["medicamento"].ToString();
                        r.Frecuencia = reader3["frecuencia"].ToString();
                        r.Dosis = Convert.ToInt32(reader3["dosis"].ToString());
                        r.UsoContinuo = reader3["USO_CONTINUO"].ToString();
                        r.UsoContinuoDesc = reader3["USO_CONTINUODESC"].ToString();
                        r.FrecuenciaDesc = reader3["FrecuenciaDESC"].ToString();
                        r.Fecha_vigencia = reader3["FECHA"].ToString();
                        r2.Add(r);
                    }
                }
            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return r2;
        }

        public List<ConsultaPreFactura> listaConsultaPreFactura(string peridodo, string prestador)
        {

            List<ConsultaPreFactura> recs = new List<ConsultaPreFactura>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".BuscarPreFacturaByPrestador", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("p_periodo", OracleDbType.Varchar2).Value = peridodo;
                    command.Parameters.Add("p_prestador", OracleDbType.Int32).Value = prestador;


                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {

                        ConsultaPreFactura newR = new ConsultaPreFactura();


                        newR.periodo = reader["periodo"].ToString();
                        newR.codigo_prestador = reader["codigo_prestador"].ToString();
                        newR.nombre = reader["nombre_afiliado"].ToString();
                        newR.fecha = Convert.ToDateTime(reader["FECHA"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");

                        newR.afiliado = reader["no_afiliado"].ToString();
                        newR.identificacion = "'" + reader["identificacion"].ToString();

                        newR.Programa = reader["NOMBRE_PROGRAMA"].ToString();
                        newR.tipo_factura = reader["tipo_facturacion"].ToString();
                        newR.autorizacion = reader["no_reclamacion"].ToString();
                        newR.monto_pagado = Convert.ToDecimal(reader["monto_pagado"].ToString());
                        newR.diagnostico = reader["diagnostico"].ToString();

                        recs.Add(newR);


                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }


        public List<ConsultaRegCencuentro> listaConsultaRegEncuentro(DateTime fecha_desde, DateTime fecha_hasta, string prestador)
        {

            List<ConsultaRegCencuentro> recs = new List<ConsultaRegCencuentro>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".BuscarRegEncuentroByPrestador", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_fec_desde", OracleDbType.Varchar2).Value = fecha_desde.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_fec_hasta", OracleDbType.Varchar2).Value = fecha_hasta.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_prestador", OracleDbType.Int32).Value = prestador;


                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var existe = false;
                        ConsultaRegCencuentro newR = new ConsultaRegCencuentro();
                        //foreach (ConsultaRegCencuentro r in recs)
                        //{
                        //    if (r.Afiliado == Convert.ToInt32(reader["AFILIADO"].ToString()))
                        //    {
                        //        existe = true;
                        //    }
                        //}
                        newR.Afiliado = Convert.ToInt32(reader["AFILIADO"].ToString());
                        newR.Nombre = reader["NOMBRE"].ToString();
                        newR.Especialidad = reader["ESPECIALIDAD"].ToString();
                        newR.Fecha = Convert.ToDateTime(reader["FECHA_CREACION"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");
                        //newR.Cod_usuario = reader["COD_USUARIO"].ToString();
                        newR.Usuario = reader["USUARIO"].ToString();
                        newR.Cedula = "'" + reader["CEDULA"].ToString();

                        if (existe == false)
                        {
                            recs.Add(newR);
                        }

                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }


        public List<ConsultaRegCencuentro> listaConsultaSegTel(DateTime fecha_desde, DateTime fecha_hasta, string prestador)
        {

            List<ConsultaRegCencuentro> recs = new List<ConsultaRegCencuentro>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".BuscarSegTelByPrestador", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_fec_desde", OracleDbType.Varchar2).Value = fecha_desde.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_fec_hasta", OracleDbType.Varchar2).Value = fecha_hasta.ToString("dd-MM-yyyy");
                    command.Parameters.Add("p_prestador", OracleDbType.Int32).Value = prestador;


                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var existe = false;
                        ConsultaRegCencuentro newR = new ConsultaRegCencuentro();
                        //foreach (ConsultaRegCencuentro r in recs)
                        //{
                        //    if (r.Afiliado == Convert.ToInt32(reader["AFILIADO"].ToString()))
                        //    {
                        //        existe = true;
                        //    }
                        //}
                        newR.Afiliado = Convert.ToInt32(reader["AFILIADO"].ToString());
                        newR.Nombre = reader["NOMBRE"].ToString();
                        newR.Especialidad = reader["ESPECIALIDAD"].ToString();
                        newR.Fecha = Convert.ToDateTime(reader["FECHA_CREACION"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");
                        //newR.Cod_usuario = reader["COD_USUARIO"].ToString();
                        newR.Usuario = reader["USUARIO"].ToString();
                        newR.Cedula = "'" + reader["CEDULA"].ToString();

                        if (existe == false)
                        {
                            recs.Add(newR);
                        }

                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }



        public List<ConsultaRegCencuentro> listaPersonasSinPluri(string prestador)
        {

            List<ConsultaRegCencuentro> recs = new List<ConsultaRegCencuentro>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".CONSULTA_CLI_SIN_PLURI", connection);
                    if (prestador != "8273981" && prestador != "8276273" && prestador != "8277721")
                    {
                        command = new OracleCommand(pkgprogramas + ".CONSULTA_CLI_SIN_REC_ENC", connection);
                    }

                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("P_PRESTADOR", OracleDbType.Int32).Value = prestador;


                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var existe = false;
                        ConsultaRegCencuentro newR = new ConsultaRegCencuentro();
                        foreach (ConsultaRegCencuentro r in recs)
                        {
                            if (r.Cedula.Replace(@"'", "") == reader["CEDULA"].ToString())
                            {
                                existe = true;
                            }
                        }
                        newR.Fecha = Convert.ToDateTime(reader["PROGRAMA_INICIO"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");
                                                                                                                      // newR.Afiliado = Convert.ToInt32(reader["AFILIADO"].ToString());
                        newR.Cedula = "'" + reader["CEDULA"].ToString();
                        newR.Nombre = reader["CLIENTE"].ToString();
                        // newR.Especialidad = reader["ESPECIALIDAD"].ToString();
                        //newR.Cod_usuario = reader["COD_USUARIO"].ToString();
                        // newR.Usuario = reader["USUARIO"].ToString();
                        newR.Fecha_ultimo_registro = "";

                        //
                        if (existe == false)
                        {
                            recs.Add(newR);
                        }



                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }
        public List<AutorizacionPendiente> listaPersonasPendientes(string prestador)
        {

            List<AutorizacionPendiente> recs = new List<AutorizacionPendiente>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".CONSULTA_REC_ENC_AUTO_P", connection);


                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;


                    command.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {

                        AutorizacionPendiente newR = new AutorizacionPendiente();

                        newR.Fecha = Convert.ToDateTime(reader["FECHA"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");
                                                                                                            // newR.Afiliado = Convert.ToInt32(reader["AFILIADO"].ToString());
                        newR.Cobertura = reader["COBERTURA"].ToString();
                        newR.Nombre = reader["NOMBRE"].ToString();
                        newR.Plastico = reader["PLASTICO"].ToString();
                        newR.Autorizacion = reader["NUM_AUTORIZACION"].ToString();

                        recs.Add(newR);


                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }

        public List<AutorizacionPendiente> listaSegTelPendientes(string prestador)
        {

            List<AutorizacionPendiente> recs = new List<AutorizacionPendiente>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".CONSULTA_SEG_TEL_AUTO_P", connection);


                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;


                    command.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {

                        AutorizacionPendiente newR = new AutorizacionPendiente();

                        newR.Fecha = Convert.ToDateTime(reader["FECHA"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");
                                                                                                            // newR.Afiliado = Convert.ToInt32(reader["AFILIADO"].ToString());
                        newR.Cobertura = reader["COBERTURA"].ToString();
                        newR.Nombre = reader["NOMBRE"].ToString();
                        newR.Plastico = reader["PLASTICO"].ToString();
                        newR.Autorizacion = reader["NUM_AUTORIZACION"].ToString();

                        recs.Add(newR);


                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }



        public List<ConsultaRegCencuentro> listaPersonasPluri(string prestador)
        {

            List<ConsultaRegCencuentro> recs = new List<ConsultaRegCencuentro>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".CONSULTA_CLI_PLURI", connection);
                    if (prestador != "8273981" && prestador != "8276273" && prestador != "8277721")
                    {
                        command = new OracleCommand(pkgprogramas + ".CONSULTA_CLI_REG_ENC", connection);
                    }
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("P_PRESTADOR", OracleDbType.Int32).Value = prestador;


                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var existe = false;
                        ConsultaRegCencuentro newR = new ConsultaRegCencuentro();
                        foreach (ConsultaRegCencuentro r in recs)
                        {
                            if (r.Cedula.Replace(@"'", "") == reader["CEDULA"].ToString())
                            {
                                existe = true;
                            }
                        }
                        newR.Fecha = Convert.ToDateTime(reader["PROGRAMA_INICIO"].ToString()).ToString("dd /MM/yyyy");//reader.GetDateTime(2).ToString("dd /MM/yyyy");
                                                                                                                      // newR.Afiliado = Convert.ToInt32(reader["AFILIADO"].ToString());
                        newR.Cedula = "'" + reader["CEDULA"].ToString();
                        newR.Nombre = reader["CLIENTE"].ToString();
                        newR.Fecha_ultimo_registro = Convert.ToDateTime(reader["Fecha_ultimo_rigistro"].ToString()).ToString("dd /MM/yyyy");
                        // newR.Especialidad = reader["ESPECIALIDAD"].ToString();
                        //newR.Cod_usuario = reader["COD_USUARIO"].ToString();
                        newR.Usuario = reader["USUARIO"].ToString();


                        //
                        if (existe == false)
                        {
                            recs.Add(newR);
                        }



                    }
                }

            }
            catch (Exception e)
            {
                //resultado.errCode = "99";
                //resultado.errMsg = e.Message;
            }
            return recs;
        }
        public List<RecetaEstatus> ListaEstatus()
        {
            List<RecetaEstatus> lista = new List<RecetaEstatus>();

            // lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });

            try
            {
                char comillas = '"';
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("DBAPER.WEB_PKG_FARMACIA.SELECT_ESTATUS_REC", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("P_REG_HEDER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new RecetaEstatus() { Codigo = Convert.ToInt32(reader["codigo"].ToString()), Descripcion = reader["Descripcion"].ToString() });
                    }
                }
            }
            catch (Exception e)
            {

            }
            return lista;
        }

        public List<SelectListItem> listaAspectoActividades()
        {
            List<SelectListItem> lista = new List<SelectListItem>();

            lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });

            try
            {
                char comillas = '"';
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkgprogramas + ".listaActividadCobertura", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new SelectListItem() { Value = reader[0].ToString(), Text = reader[1].ToString() });
                    }
                }
            }
            catch (Exception e)
            {

            }
            return lista;
        }
        public List<SelectListItem> ListaDiagnosticos(string cod_prod)
        {
            List<SelectListItem> lista = new List<SelectListItem>();

            lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });

            try
            {
                char comillas = '"';
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".p_consulta_dianostico", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_NUMSESSION", OracleDbType.Int64).Value = long.Parse(cod_prod);
                    command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = DBNull.Value;
                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new SelectListItem() { Value = reader[0].ToString(), Text = reader[0].ToString() + " - " + reader[1].ToString().Replace(comillas.ToString(), string.Empty) });
                    }
                }
            }
            catch (Exception e)
            {

            }
            return lista;
        }
        public List<SelectListItem> ListaActividadFisica(string cod_prod)
        {
            List<SelectListItem> lista = new List<SelectListItem>();

            lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Aeróbico", Value = "1" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Caminar", Value = "2" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Ciclismo", Value = "3" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Correr / Trotar", Value = "4" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Entrenamiento", Value = "5" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Nadar", Value = "6" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Ninguna", Value = "7" });

            //try
            //{
            //    char comillas = '"';
            //    using (OracleConnection connection = new OracleConnection(oraConn))
            //    {
            //        connection.Open();
            //        OracleCommand command = new OracleCommand(pkg + ".p_consulta_dianostico", connection);
            //        command.BindByName = true;
            //        command.CommandType = CommandType.StoredProcedure;
            //        command.Parameters.Add("P_NUMSESSION", OracleDbType.Int64).Value = long.Parse(cod_prod);
            //        command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = DBNull.Value;
            //        command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            //        OracleDataReader reader = command.ExecuteReader();
            //        while (reader.Read())
            //        {
            //            lista.Add(new SelectListItem() { Value = reader[0].ToString(), Text = reader[0].ToString() + " - " + reader[1].ToString().Replace(comillas.ToString(), string.Empty) });
            //        }
            //    }
            //}
            //catch (Exception e)
            //{

            //}
            return lista;
        }
        public List<SelectListItem> ListaSituaciones(string cod_prod)
        {
            List<SelectListItem> lista = new List<SelectListItem>();

            lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Agotamiento", Value = "1" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Anorexia", Value = "2" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Decoloración de las uñas", Value = "3" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Diarrea", Value = "4" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Disnea", Value = "5" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Disfunción eréctil", Value = "6" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Disfunción sexual", Value = "7" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dolor de estómago", Value = "8" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dolor de extremidades", Value = "9" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dolor de pecho", Value = "10" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Cefalea", Value = "0" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Enfermedades por calor", Value = "11" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Estreñimiento", Value = "12" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Fiebre", Value = "13" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Hematoquecia", Value = "14" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Estreñimiento", Value = "15" });
            lista.Add(new SelectListItem() { Text = "Incontinencia urinaria", Value = "16" });
            lista.Add(new SelectListItem() { Text = "Mareos", Value = "17" });
            lista.Add(new SelectListItem() { Text = "Pérdida de peso", Value = "18" });
            lista.Add(new SelectListItem() { Text = "Prurito", Value = "19" });
            lista.Add(new SelectListItem() { Text = "Retención de Líquido", Value = "20" });
            lista.Add(new SelectListItem() { Text = "Rectorragia", Value = "21" });
            lista.Add(new SelectListItem() { Text = "Tos", Value = "22" });
            lista.Add(new SelectListItem() { Text = "Visión Borrosa", Value = "23" });


            lista.Add(new SelectListItem() { Text = "Epistaxis", Value = "24" });
            lista.Add(new SelectListItem() { Text = "Hemoptisis", Value = "25" });
            //lista.Add(new SelectListItem() { Text = "Ninguna", Value = "26" });
            //lista.Add(new SelectListItem() { Text = "Otro", Value = "27" });
            //try
            //{
            //    char comillas = '"';
            //    using (OracleConnection connection = new OracleConnection(oraConn))
            //    {
            //        connection.Open();
            //        OracleCommand command = new OracleCommand(pkg + ".p_consulta_dianostico", connection);
            //        command.BindByName = true;
            //        command.CommandType = CommandType.StoredProcedure;
            //        command.Parameters.Add("P_NUMSESSION", OracleDbType.Int64).Value = long.Parse(cod_prod);
            //        command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = DBNull.Value;
            //        command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            //        OracleDataReader reader = command.ExecuteReader();
            //        while (reader.Read())
            //        {
            //            lista.Add(new SelectListItem() { Value = reader[0].ToString(), Text = reader[0].ToString() + " - " + reader[1].ToString().Replace(comillas.ToString(), string.Empty) });
            //        }
            //    }
            //}
            //catch (Exception e)
            //{

            //}
            return lista;
        }
        public List<SelectListItem> ListaAlimentos(string cod_prod)
        {
            List<SelectListItem> lista = new List<SelectListItem>();

            lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dieta Saludable", Value = "1" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dieta para insuficiencia renal", Value = "2" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas alta en carbohidratos", Value = "3" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas alta en grasas", Value = "4" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas alta en proteínas", Value = "5" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas alta en vegetales", Value = "6" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas baja en proteínas", Value = "7" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas bajas en calorías", Value = "8" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas bajas en grasas", Value = "9" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas bajas en hidratos de carbono", Value = "10" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas proteicas, bajas en hidratos de carbono", Value = "11" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Dietas vegetariana", Value = "12" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Otra", Value = "13" });



            //try
            //{
            //    char comillas = '"';
            //    using (OracleConnection connection = new OracleConnection(oraConn))
            //    {
            //        connection.Open();
            //        OracleCommand command = new OracleCommand(pkg + ".p_consulta_dianostico", connection);
            //        command.BindByName = true;
            //        command.CommandType = CommandType.StoredProcedure;
            //        command.Parameters.Add("P_NUMSESSION", OracleDbType.Int64).Value = long.Parse(cod_prod);
            //        command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = DBNull.Value;
            //        command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            //        OracleDataReader reader = command.ExecuteReader();
            //        while (reader.Read())
            //        {
            //            lista.Add(new SelectListItem() { Value = reader[0].ToString(), Text = reader[0].ToString() + " - " + reader[1].ToString().Replace(comillas.ToString(), string.Empty) });
            //        }
            //    }
            //}
            //catch (Exception e)
            //{

            //}
            return lista;
        }

        public List<SelectListItem> ListaMedicamentos(string cod_prod)
        {
            List<SelectListItem> lista = new List<SelectListItem>();

            lista.Add(new SelectListItem() { Selected = true, Text = "Seleccione...", Value = "0" });
            lista.Add(new SelectListItem() { Selected = false, Text = "Adherente ", Value = "1" });
            lista.Add(new SelectListItem() { Selected = false, Text = "No adherente", Value = "2" });
            lista.Add(new SelectListItem() { Selected = false, Text = "No adhrente-precio", Value = "3" });
            lista.Add(new SelectListItem() { Selected = false, Text = "No adhrente- recogido", Value = "4" });
            lista.Add(new SelectListItem() { Selected = false, Text = "No adhrente-cobertura", Value = "5" });




            //try
            //{
            //    char comillas = '"';
            //    using (OracleConnection connection = new OracleConnection(oraConn))
            //    {
            //        connection.Open();
            //        OracleCommand command = new OracleCommand(pkg + ".p_consulta_dianostico", connection);
            //        command.BindByName = true;
            //        command.CommandType = CommandType.StoredProcedure;
            //        command.Parameters.Add("P_NUMSESSION", OracleDbType.Int64).Value = long.Parse(cod_prod);
            //        command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = DBNull.Value;
            //        command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            //        OracleDataReader reader = command.ExecuteReader();
            //        while (reader.Read())
            //        {
            //            lista.Add(new SelectListItem() { Value = reader[0].ToString(), Text = reader[0].ToString() + " - " + reader[1].ToString().Replace(comillas.ToString(), string.Empty) });
            //        }
            //    }
            //}
            //catch (Exception e)
            //{

            //}
            return lista;
        }

        // validar si la persona tiene programas diferentes a paliativos
        public Boolean Validar_programasNoPaliativos(string cdperson)
        {
            Boolean resultado = false;

            try
            {

                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("pkg_programas_ws.VALIDAR_PROGRAMAS", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_CDPERSON", OracleDbType.Int32).Value = cdperson;

                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        resultado = true;
                    }
                }
            }
            catch (Exception e)
            {

            }
            return resultado;
        }

        // validar si la persona tiene plan PDSS
        public Boolean Validar_plan_PDSS(string cdperson)
        {
            Boolean resultado = false;

            try
            {

                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("pkg_programas_ws.VALIDAR_PLAN_AFILIADO", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_CDPERSON", OracleDbType.Int32).Value = cdperson;

                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        resultado = true;
                    }
                }
            }
            catch (Exception e)
            {

            }
            return resultado;
        }

        public Boolean Validar_reg_enc(string cdperson, ref string meses)
        {
            Boolean resultado = false;

            try
            {

                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand("pkg_programas_ws.VALIDAR_REG_ENC_RECETA", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_CDPERSON", OracleDbType.Int32).Value = cdperson;

                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        resultado = true;
                        meses = reader["MESES"].ToString();
                    }
                }
            }
            catch (Exception e)
            {

            }
            return resultado;
        }

        public List<Remitente> ListaRemitentes(string codigo)
        {
            List<Remitente> lista = new List<Remitente>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".consulta_remitente_codigo", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_CODIGO", OracleDbType.Int64).Value = codigo;
                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {

                        lista.Add(new Remitente()
                        {
                            codigo = reader["codigo"].ToString(),
                            descripcion = reader["nombre"].ToString(),
                            especialidades = reader["especialidad"].ToString(),
                            pbs = reader["pbs"].ToString(),
                            institucional = reader["institucional"].ToString(),
                            tiporemitente = reader["tip_med"].ToString()
                        });
                    }
                }
            }
            catch (Exception e)
            {

            }
            return lista;
        }

        public PreFactura ResumenPrefactura(string periodo, string prestador)
        {
            PreFactura lista = new PreFactura();
            lista.detalle = new List<DetallePreFactura>();

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkgprogramas + ".BuscarPreFacturaResumen", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_prestador", OracleDbType.Int64).Value = prestador;
                    command.Parameters.Add("p_periodo", OracleDbType.Varchar2).Value = periodo;
                    command.Parameters.Add("p_resul", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    lista.valor_total = 0;
                    while (reader.Read())
                    {
                        lista.periodo = periodo;
                        lista.fecha_desde = Convert.ToDateTime(reader["fecha_desde"].ToString()).ToString("dd /MM/yyyy");
                        lista.fecha_hasta = Convert.ToDateTime(reader["fecha_hasta"].ToString()).ToString("dd /MM/yyyy");
                        lista.pss = reader["pss"].ToString();
                        lista.valor_total += Convert.ToDecimal(reader["monto_a_facturar"].ToString());
                        lista.detalle.Add(new DetallePreFactura()
                        {
                            ramo = reader["ramo"].ToString(),
                            programa = reader["programa"].ToString(),
                            cantidad_afiliados = reader["CANTIDAD_AFILIADOS"].ToString(),
                            monto_a_facturar = Convert.ToDecimal(reader["monto_a_facturar"].ToString()),
                            costo_programa = Convert.ToDecimal(reader["costo_programa"].ToString())
                        });
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return lista;
        }

        public List<SelectListItem> SListaCoberturas(string session, string P_Solo_Voluntario)
        {
            List<SelectListItem> lista = new List<SelectListItem>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(pkg + ".p_lista_cobertura", connection))
                    {
                        command.BindByName = true;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = session;
                        command.Parameters.Add("P_Solo_Voluntario", OracleDbType.Varchar2).Value = P_Solo_Voluntario;
                        command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        OracleDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            lista.Add(new SelectListItem()
                            {
                                Text = reader[1].ToString(),
                                Value = reader[0].ToString()/*,
                                   Group = reader[3].ToString()
                                tip_cob = reader[2].ToString(),
                                desc_tip_cob = reader[3].ToString(),
                                codigo = reader[0].ToString(),
                                descripcion = reader[1].ToString(),
                                MontoEditable = reader["monto_editable"].ToString()*/
                            });
                        }
                    }
                }

            }
            catch (Exception e)
            {

            }
            return lista;
        }
        public bool validaCapitadoSanistas(string prestador)
        {
            var result = false;
            var EsCapitado = "";
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd2 = new OracleCommand($"SELECT F_VALIDA_CONTRATO_ESP_LIMITE({prestador}) FROM DUAL", con))
                {
                    cmd2.CommandType = CommandType.Text;


                    cmd2.Connection.Open();
                    var dataread = cmd2.ExecuteReader();



                    while (dataread.Read())
                    {
                        EsCapitado = dataread[0].ToString();
                    }


                    cmd2.Connection.Close();


                }
            }

            if (EsCapitado == "OK")
            {
                return true;
            }


            return result;
        }

        public string mensajeSanistas(string prestador)
        {

            var EsCapitado = "";
            using (OracleConnection con = new OracleConnection(oraConn))
            {
                using (OracleCommand cmd2 = new OracleCommand($"SELECT F_VALIDA_CONTRATO_ESP_LIMITE({prestador}) FROM DUAL", con))
                {
                    cmd2.CommandType = CommandType.Text;


                    cmd2.Connection.Open();
                    var dataread = cmd2.ExecuteReader();



                    while (dataread.Read())
                    {
                        EsCapitado = dataread[0].ToString();
                    }
                    if (EsCapitado == "OK")
                    {
                        EsCapitado = "";
                    }


                    cmd2.Connection.Close();


                }
            }



            return EsCapitado;
        }

        public detalleCobertura DetalleCobertura(string session, string tipoAfiliado, string tipoCobertura, string cobertura, int frecuencia = 1)
        {

            detalleCobertura detalle = new detalleCobertura();
            detalle.errCode = "0";
            detalle.errMsg = "";

            try
            {

                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".detalle_cobertura2", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_numsession", OracleDbType.Double).Value = session;
                    command.Parameters.Add("p_tip_pla_afi", OracleDbType.Varchar2, 255).Value = tipoAfiliado;
                    command.Parameters.Add("p_cobertura", OracleDbType.Varchar2, 255).Value = cobertura;
                    command.Parameters.Add("P_FRECUENCIA", OracleDbType.Int64).Value = frecuencia;

                    command.Parameters.Add("p_desc_cob", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_monto_rec", OracleDbType.Double).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_monto_pag", OracleDbType.Double).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_por_coa", OracleDbType.Double).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_cod_leyenda", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_desc_leyenda", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_servicio", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_plan", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_servicio_eq", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_habilFrecuencia", OracleDbType.Varchar2, 5).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_tipo_cobertura", OracleDbType.Varchar2, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("p_requiere_imagen", OracleDbType.Varchar2, 5).Direction = ParameterDirection.Output;
                    command.ExecuteNonQuery();

                    if (command.Parameters["p_desc_leyenda"].Value.ToString().ToLower() != "ok")
                    {
                        detalle.errCode = "06";
                        detalle.reclamado = 0;
                        detalle.pagado = 0;
                        detalle.diferencia = 0;
                        detalle.porciento = "0";
                        detalle.servicio = "";
                        detalle.plan = "";
                        detalle.servicio_eq = "";
                        detalle.habilFrecuencia = "";
                        detalle.requiereImagen = "";
                        detalle.tipoCobertura = "";
                    }
                    else
                    {
                        double rec, pag;

                        rec = Convert.ToDouble(command.Parameters["p_monto_rec"].Value.ToString());
                        pag = Convert.ToDouble(command.Parameters["p_monto_pag"].Value.ToString());
                        detalle.reclamado = rec;
                        detalle.pagado = pag;
                        detalle.diferencia = rec - pag;

                        //if (command.Parameters["p_por_coa"].Value.ToString() == "0")
                        //    detalle.porciento = string.Empty;
                        //else
                        //    detalle.porciento = command.Parameters["p_por_coa"].Value.ToString().Trim();

                        detalle.porciento = ProgramasHelpers.CalcularPorciento((decimal)detalle.reclamado, (decimal)detalle.diferencia).ToString();


                        detalle.servicio = command.Parameters["p_servicio"].Value.ToString().Trim();
                        detalle.plan = command.Parameters["p_plan"].Value.ToString().Trim();
                        detalle.servicio_eq = command.Parameters["p_servicio_eq"].Value.ToString().Trim();
                        detalle.habilFrecuencia = command.Parameters["p_habilFrecuencia"].Value.ToString() == "S" ? "" : "DISABLED";
                        detalle.tipoCobertura = command.Parameters["p_tipo_cobertura"].Value.ToString();

                        detalle.requiereImagen = command.Parameters["p_requiere_imagen"].Value.ToString().Trim();
                    }
                    detalle.errMsg = command.Parameters["p_desc_leyenda"].Value.ToString().Trim();
                    if (detalle.errMsg.Contains("ARS Palic"))
                    {
                        detalle.errMsg = detalle.errMsg.Replace("ARS Palic", "Mapfre Salud ARS");
                    }
                }
            }
            catch (Exception e)
            {
                detalle.reclamado = 0;
                detalle.pagado = 0;
                detalle.diferencia = 0;
                detalle.tipoCobertura = "";
                detalle.porciento = "0";
                detalle.errCode = "99";
                detalle.errMsg = e.Message;
            }
            return detalle;
        }

        public List<Coberturas> ListaCoberturas(string session, string P_Solo_Voluntario)
        {
            List<Coberturas> lista = new List<Coberturas>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    // p_lista_cobertura fue cambiado por p_lista_coberturaProgramas para incluir las coberturas dental
                    using (OracleCommand command = new OracleCommand(pkg + ".p_lista_coberturaProgramas", connection))
                    {
                        command.BindByName = true;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = session;
                        command.Parameters.Add("P_Solo_Voluntario", OracleDbType.Varchar2).Value = P_Solo_Voluntario;
                        command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        OracleDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            lista.Add(new Coberturas()
                            {
                                tip_cob = reader[2].ToString(),
                                desc_tip_cob = reader[3].ToString(),
                                codigo = reader[0].ToString(),
                                descripcion = reader[1].ToString(),
                                MontoEditable = reader["monto_editable"].ToString()
                            });
                        }
                    }
                }

            }
            catch (Exception e)
            {

            }
            return lista;
        }

        public List<Remitente> ListaRemitentes(string filtro, string plan)
        {
            List<Remitente> lista = new List<Remitente>();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(pkg + ".p_consulta_remitente", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("p_cadena", OracleDbType.Varchar2).Value = filtro.ToUpper();

                    if (plan == "BASICO")
                        command.Parameters.Add("p_pbs", OracleDbType.Varchar2).Value = "S";
                    else
                        command.Parameters.Add("p_pbs", OracleDbType.Varchar2).Value = DBNull.Value;

                    command.Parameters.Add("p_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Remitente()
                        {
                            codigo = reader["codigo"].ToString(),
                            descripcion = reader["nombre"].ToString(),
                            especialidades = reader["especialidad"].ToString(),
                            pbs = reader["pbs"].ToString(),
                            institucional = reader["institucional"].ToString(),
                            tiporemitente = reader["tip_med"].ToString()
                        }
                        );
                    }
                }

            }
            catch (Exception e)
            {

            }
            return lista;
        }

        public List<ReclamacionImagen> ListaReclamacionesImagenes(int NoPrestador)
        {
            List<ReclamacionImagen> reclamacionesImagenes = new List<ReclamacionImagen>();

            using (OracleConnection connection = new OracleConnection(oraConn))
            {
                connection.Open();

                using (OracleCommand command = connection.CreateCommand())
                {
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = pkg + ".PENDIENTE_IMAGENES";
                    command.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = NoPrestador;
                    command.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    OracleDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        ReclamacionImagen obj = new ReclamacionImagen()
                        {
                            afiliado = reader["AFILIADO"].ToString(),
                            anio = reader["ANO"].ToString(),
                            ramo = reader["RAMO"].ToString(),
                            secuencial = reader["SECUENCIAL"].ToString(),
                            cobertura = reader["COBERTURA"].ToString(),
                            descripcion = reader["DESCRIPCION"].ToString(),
                            fecha = reader["FEC_APE"].ToString(),
                            cant_imagenes = reader["cant_imagenes"].ToString()
                        };

                        reclamacionesImagenes.Add(obj);
                    }


                }

            }


            return reclamacionesImagenes;
        }

        //public ReclamacionHeader consulta_detalles_reclamacion(int reclamante, string anio, string ramo, string reclamo, string tipo, string usuario, string afiliado)
        //{
        //    ReclamacionHeader reclamacionHeader = null;
        //    using (OracleConnection connection = new OracleConnection(oraConn))
        //    {
        //        connection.Open();

        //        using (OracleCommand command = connection.CreateCommand())
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.CommandText = pkg + ".p_cosulta_reclamacion";
        //            command.Parameters.Add("p_codprod", OracleDbType.Int64).Value = reclamante;

        //            command.Parameters.Add("p_ano", OracleDbType.Varchar2).Value = anio;
        //            command.Parameters.Add("p_ramo", OracleDbType.Varchar2).Value = ramo;
        //            command.Parameters.Add("P_reclamo", OracleDbType.Varchar2).Value = reclamo;
        //            command.Parameters.Add("p_tipo", OracleDbType.Varchar2).Value = tipo;
        //            command.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuario;

        //            var headerCursor = command.Parameters.Add("p_reg_heder", OracleDbType.RefCursor);
        //            headerCursor.Direction = ParameterDirection.Output;
        //            var headerDetalles = command.Parameters.Add("p_reg_detail", OracleDbType.RefCursor);
        //            headerDetalles.Direction = ParameterDirection.Output;

        //            command.ExecuteNonQuery();

        //            OracleDataReader header = headerCursor.Value == null ? null : (OracleDataReader)headerCursor.Value;
        //            OracleDataReader detalles = headerCursor.Value == null ? null : (OracleDataReader)headerDetalles.Value;


        //            if (header != null && header.Read()) {

        //                reclamacionHeader = new ReclamacionHeader() {
        //                    afiliado = header[0].ToString(),
        //                    nom_ase = header[1].ToString(),
        //                    edad = header[2].ToString().Length > 0 ? header[2].ToString() + "Años" : "",
        //                    sexo = header[3].ToString() == "M" ? "MASCULINO" : "FEMENINO",
        //                    tip_afi = header[4].ToString(),
        //                    fec_img = header[5].ToString(),
        //                    ced_act = header[6].ToString(),
        //                    parentezco = header[7].ToString(),
        //                    tip_rec = header[8].ToString(),
        //                    proveedor_remitente = header[9].ToString(),
        //                    nombre_prov_remitente = header[10].ToString(),
        //                    diagnostico = header[11].ToString(),
        //                    desc_diagnostico = header[12].ToString(),
        //                    monto_rec = header[13].ToString(),
        //                    monto_pag = header[14].ToString(),
        //                    monto_diferencia = header[15].ToString(),
        //                    session = header[16].ToString(),
        //                    desc_estatus = header[17].ToString(),
        //                    tip_pla_afi = header[18].ToString(),
        //                    comentario = header[19].ToString(),
        //                    tel_casa = header[20].ToString(),
        //                    tel_cel = header[21].ToString(),
        //                    tel_otro = header[22].ToString(),
        //                    fecha_reclamo = header[23].ToString(),
        //                    usu_crea = header[24].ToString(),
        //                    usu_mod = header[25].ToString(),
        //                };

        //                //using (var fileStream = new System.IO.FileStream(HttpContext.Current.Request.PhysicalApplicationPath + "\\images\\test_pic.jpg", System.IO.FileMode.Open))
        //                //{
        //                //    System.IO.MemoryStream mem = new System.IO.MemoryStream();
        //                //    fileStream.CopyTo(mem);
        //                //    reclamacionHeader.image = BitConverter.ToString(mem.GetBuffer()).Replace("-", ""); ;

        //                //}

        //                //string foto = getImage(reclamacionHeader.ced_act);

        //                //reclamacionHeader.image = foto;

        //                if (detalles != null)
        //                {
        //                    while (detalles.Read())
        //                    {
        //                        reclamacionHeader.detalles.Add(new ReclamacionDetalles()
        //                        {
        //                            cobertura = detalles["cobertura"].ToString(),
        //                            descripcion = detalles["descripcion"].ToString(),
        //                            Dif = detalles["Dif"].ToString(),
        //                            frecuencia = detalles["frecuencia"].ToString(),
        //                            mon_pag = detalles["mon_pag"].ToString(),
        //                            mon_rec = detalles["mon_rec"].ToString(),
        //                            por_coa = detalles["por_coa"].ToString(),
        //                        });
        //                    }
        //                }

        //            }
        //        }

        //    }

        //    //foreach (var prop in reclamacionHeader.GetType().GetProperties())
        //    //{
        //    //    if (prop.PropertyType == typeof(string) && prop.GetValue(reclamacionHeader) != null && prop.GetValue(reclamacionHeader).ToString().Length == 0)
        //    //        prop.SetValue(reclamacionHeader, "N/A");
        //    //}

        //    return reclamacionHeader;

        //}
        public string actualizar_PreReclamacion(string reclamo, string estatus, string observacion)
        {
            using (OracleConnection connection = new OracleConnection(oraConn))
            {
                using (OracleCommand command = connection.CreateCommand())
                {
                    connection.Open();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = pkgprogramas + ".ACTUALIZAR_PRE_RECLAMO";
                    command.BindByName = true;
                    command.Parameters.Add("P_RECLAMO", OracleDbType.Int64).Value = reclamo;
                    command.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                    command.Parameters.Add("P_OBSERVACION", OracleDbType.Varchar2).Value = observacion;
                    try
                    {
                        command.ExecuteNonQuery();
                        return "0";
                    }
                    catch (Exception)
                    {

                        return "01";
                    }




                }
            }
        }


        public string cancelar_reclamacion(string cod_prod, string afiliado, string reclamacion, string numSession, string comentario, string usuario, string autorizacion)
        {
            using (OracleConnection connection = new OracleConnection(oraConn))
            {
                using (OracleCommand command = connection.CreateCommand())
                {
                    connection.Open();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = pkg + ".cancela_reclamacion";
                    command.BindByName = true;
                    command.Parameters.Add("p_codprod", OracleDbType.Int64).Value = cod_prod;
                    command.Parameters.Add("p_afiliado", OracleDbType.Int64).Value = afiliado;
                    command.Parameters.Add("P_RECLAMACION", OracleDbType.Int64).Value = reclamacion;
                    command.Parameters.Add("P_NUMSESSION", OracleDbType.Int64).Value = numSession;
                    command.Parameters.Add("p_comentario", OracleDbType.Varchar2).Value = comentario;
                    command.Parameters.Add("P_VERF", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    var cursor = ((OracleRefCursor)command.Parameters["P_VERF"].Value).GetDataReader();

                    if (cursor.Read())
                    {
                        //HACER UDPATE PARA AGREGAR EL USUARIO QUE ACTUALIZA
                        var rec = autorizacion.Split('-');
                        command.Parameters.Clear();
                        command.CommandText = pkg + ".UPDATE_RECL_USUARIO";

                        command.Parameters.Add("P_ANO", OracleDbType.Int64).Value = rec[0];
                        command.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = rec[1];
                        command.Parameters.Add("P_RECLAMO", OracleDbType.Int64).Value = rec[2];
                        command.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                        ;
                        command.ExecuteNonQuery();
                        return cursor[0].ToString();
                    }

                    return null;

                }
            }
        }

        public void procesa_reclamacion_imagen(ReclamacionImagen reclamacion)
        {
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.BindByName = true;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = pkg + ".UPDATE_IMAGENES";
                        command.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = reclamacion.cobertura;
                        command.Parameters.Add("P_ANIO", OracleDbType.Int64).Value = reclamacion.anio;
                        command.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = reclamacion.ramo;
                        command.Parameters.Add("P_SECUENCIAL", OracleDbType.Int64).Value = reclamacion.secuencial;

                        var result = command.ExecuteScalar();
                    }
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public ConfiguracionDentagrama GetConfiguracionDentagrama(string cobertura)
        {
            ConfiguracionDentagrama configuracion = new ConfiguracionDentagrama();
            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();
                    OracleCommand command = new OracleCommand(pkg + ".SELECT_CONF_ODONTOGRAMA", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_COBERTURA", OracleDbType.Varchar2).Value = cobertura;
                    command.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    OracleDataReader reader = ((OracleRefCursor)command.Parameters["P_RESULT"].Value).GetDataReader();

                    if (reader.Read())
                    {
                        configuracion.cobertura = reader[0].ToString();
                        configuracion.tipoSeleccion = reader[1].ToString();
                        configuracion.color = reader[2].ToString();
                        configuracion.fechaCreacion = reader[3].ToString();

                        return configuracion;

                    }
                    else
                    {
                        return null;
                    }

                }
            }
            catch (Exception e)
            {
                return null;
            }


        }


        public void GuardarDentagrama(string reclamacion, IEnumerable<ConfiguracionDentagrama> dataDientes)
        {
            foreach (var conf in dataDientes)
            {
                conf.dientes = conf.dientes.Where(x => x.parteAbajo != false && x.parteArriba != false && x.parteCentral != false && x.parteDerecha != false && x.parteIzquierda != false).ToList();
            }

            using (OracleConnection conn = new OracleConnection(oraConn))
            {
                conn.Open();

                foreach (var conf in dataDientes)
                {
                    foreach (var diente in conf.dientes)
                    {
                        using (OracleCommand command = conn.CreateCommand())
                        {
                            command.BindByName = true;
                            string[] reclamacion_parts = reclamacion.Split('-');

                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = pkg + ".INSERT_DENTAGRAMA_DIENTE";


                            command.Parameters.Add("P_RECLAMACION", OracleDbType.Int64).Value = decimal.Parse(reclamacion_parts[2]);
                            command.Parameters.Add("P_AFILIADO", OracleDbType.Int64).Value = conf.afiliado;
                            command.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = conf.cobertura;
                            command.Parameters.Add("P_ANO", OracleDbType.Int64).Value = decimal.Parse(reclamacion_parts[0]);
                            command.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = decimal.Parse(reclamacion_parts[1]);
                            command.Parameters.Add("P_DIENTE", OracleDbType.Int64).Value = diente.numDiente;

                            command.Parameters.Add("P_CENTRO", OracleDbType.Int64).Value = diente.parteCentral;
                            command.Parameters.Add("P_ABAJO", OracleDbType.Int64).Value = diente.parteAbajo;
                            command.Parameters.Add("P_ARRIBA", OracleDbType.Int64).Value = diente.parteArriba;
                            command.Parameters.Add("P_IZQUIERDA", OracleDbType.Int64).Value = diente.parteIzquierda;
                            command.Parameters.Add("P_DERECHA", OracleDbType.Int64).Value = diente.parteDerecha;

                            command.ExecuteNonQuery();

                        }

                    }
                }

            }
        }

        public int GuardarObjetoCotizacion(CotizarInstance instance, DateTime fechaCreacion)
        {
            int codigo = 0;
            using (var conn = new OracleConnection(oraConn))
            {
                conn.Open();
                using (OracleCommand command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    string[] diagnosticoArr = instance.header.diagnostico.Split('-');

                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = pkg + ".P_INSERT_HEADER_COTIZACION";
                    command.Parameters.Add("P_AFILIADO", OracleDbType.Varchar2).Value = instance.header.afiliado;
                    command.Parameters.Add("P_CEDULA", OracleDbType.Varchar2).Value = instance.header.cedula;
                    command.Parameters.Add("P_NOM_ASE", OracleDbType.Varchar2).Value = instance.header.nom_ase;
                    command.Parameters.Add("P_SEXO", OracleDbType.Varchar2).Value = instance.header.sexo;
                    command.Parameters.Add("P_TIP_ASE", OracleDbType.Varchar2).Value = instance.header.tip_ase;
                    command.Parameters.Add("P_NUM_TEL", OracleDbType.Varchar2).Value = instance.header.num_tel;
                    command.Parameters.Add("P_EDAD", OracleDbType.Int64).Value = Convert.ToInt64(instance.header.edad);
                    command.Parameters.Add("P_DIAGNOSTICO", OracleDbType.Varchar2).Value = diagnosticoArr[0].Trim();
                    command.Parameters.Add("P_FEC_INGRESO", OracleDbType.Date).Value = DateTime.Parse(instance.header.fec_ingreso);
                    command.Parameters.Add("P_REMITENTE", OracleDbType.Varchar2).Value = instance.header.remitente;
                    command.Parameters.Add("P_FEC_TRA", OracleDbType.Date).Value = fechaCreacion;
                    command.Parameters.Add("P_PARENTESCO", OracleDbType.Varchar2).Value = instance.header.parentesco;
                    command.Parameters.Add("P_TIPO_PLAN", OracleDbType.Varchar2).Value = instance.header.tipo_plan;

                    var result = command.Parameters.Add("P_CODIGO", OracleDbType.Int64);
                    result.Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    codigo = int.Parse(result.Value.ToString());
                    instance.header.codigo = codigo;
                    instance.header.diagnostico = diagnosticoArr[0];
                    instance.header.diagnostico_desc = diagnosticoArr[1];

                    instance.header.fec_tra = fechaCreacion.ToString("MM/dd/yyyy");
                    instance.header.sexo = instance.header.sexo == "M" ? "MASCULINO" : "FEMENINO";

                    switch (instance.header.tipo_plan)
                    {
                        case "A":
                            instance.header.tipo_plan = "BASICO Y PREPAGO";
                            break;
                        case "C":
                            instance.header.tipo_plan = "PREPAGO";
                            break;
                        default:
                            instance.header.tipo_plan = "BASICO";
                            break;
                    }

                    foreach (CotizacionDetallesCobertura detalles in instance.detalles)
                    {
                        if (codigo > 0)
                        {

                            decimal rec = Convert.ToDecimal(detalles.precio_rec);
                            decimal diff = Convert.ToDecimal(detalles.diferencia);

                            detalles.codigo = codigo;
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = pkg + ".P_INSERT_DETALLE_COTIZACION";
                            command.Parameters.Clear();
                            command.Parameters.Add("P_CODIGO", OracleDbType.Int64).Value = codigo;
                            command.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = Convert.ToInt32(detalles.cobertura);
                            command.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = detalles.descripcion;
                            command.Parameters.Add("P_CANTIDAD", OracleDbType.Int64).Value = Convert.ToInt32(detalles.cantidad);
                            command.Parameters.Add("P_PRECIO_UND", OracleDbType.Int64).Value = Convert.ToInt32(detalles.precio_und);
                            command.Parameters.Add("P_PRECIO_REC", OracleDbType.Int64).Value = rec;
                            command.Parameters.Add("P_MONTO_PAG", OracleDbType.Int64).Value = Convert.ToInt32(detalles.monto_pag);
                            command.Parameters.Add("P_DIFERENCIA", OracleDbType.Int64).Value = diff;
                            command.Parameters.Add("P_PORCIENTO", OracleDbType.Int64).Value = ProgramasHelpers.CalcularPorciento(rec, diff); // Convert.ToInt32(detalles.porciento);

                            command.ExecuteNonQuery();

                        }
                    }
                }
            }

            return 1;
        }

        public Dentagrama ConsultaDentagrama(string ano, string ramo, string secuencial)
        {
            var result = new Dentagrama();

            result.dientes = new List<Diente>();

            using (var conn = new OracleConnection(oraConn))
            {
                conn.Open();
                using (OracleCommand command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = pkg + ".SELECT_DENTAGRAMA";
                    command.Parameters.Add("P_ANO", OracleDbType.Int64).Value = Convert.ToInt32(ano);
                    command.Parameters.Add("P_RECLAMO", OracleDbType.Int64).Value = Convert.ToInt32(secuencial);
                    command.Parameters.Add("P_RAMO", OracleDbType.Int64).Value = Convert.ToInt32(ramo);


                    var detalles = command.Parameters.Add("P_CURSOR", OracleDbType.RefCursor);
                    detalles.Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();


                    OracleDataReader reader = ((OracleRefCursor)detalles.Value).GetDataReader();





                    while (reader.Read())
                    {
                        Diente cob = new Diente();
                        result.cobertura = reader["cobertura"].ToString();
                        result.afiliado = Convert.ToInt32(reader["afiliado"].ToString());
                        cob.parteDerecha = Convert.ToBoolean(Convert.ToInt32(reader["derecha"].ToString()));
                        cob.parteIzquierda = Convert.ToBoolean(Convert.ToInt32(reader["izquierda"].ToString()));
                        cob.parteAbajo = Convert.ToBoolean(Convert.ToInt32(reader["abajo"].ToString()));
                        cob.parteArriba = Convert.ToBoolean(Convert.ToInt32(reader["arriba"].ToString()));
                        cob.parteCentral = Convert.ToBoolean(Convert.ToInt32(reader["centro"].ToString()));
                        cob.numDiente = Convert.ToInt32(reader["diente"].ToString());

                        cob.existe = true;
                        result.dientes.Add(cob);
                    }

                    //h.afiliado = headerAdapter["AFILIADO"].ToString();
                    //h.codigo = Convert.ToInt32(headerAdapter["CODIGO"].ToString());
                    //h.nom_ase = headerAdapter["NOM_ASE"].ToString();
                    //h.sexo = headerAdapter["SEXO"].ToString();
                    //h.tip_ase = headerAdapter["TIP_ASE"].ToString();
                    //h.num_tel = Convert.ToInt32(headerAdapter["NUM_TEL"]);
                    //h.edad = Convert.ToInt32(headerAdapter["EDAD"]);
                    //h.afiliado = headerAdapter["AFILIADO"];
                    //h.afiliado = headerAdapter["AFILIADO"];

                    return result;


                }
            }


            return null;
        }

        public CotizarInstance ConsultaCotizacion(string codigo)
        {
            CotizarInstance instance;
            using (var conn = new OracleConnection(oraConn))
            {
                conn.Open();
                using (OracleCommand command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = pkg + ".P_CONSULTA_COTIZACION";
                    command.Parameters.Add("P_CODIGO", OracleDbType.Int64).Value = Convert.ToInt32(codigo);

                    var header = command.Parameters.Add("P_HEADER", OracleDbType.RefCursor);
                    header.Direction = ParameterDirection.Output;

                    var detalles = command.Parameters.Add("P_DETALLES", OracleDbType.RefCursor);
                    detalles.Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    OracleDataReader headerAdapter = ((OracleRefCursor)header.Value).GetDataReader();
                    OracleDataReader detallesAdapter = ((OracleRefCursor)detalles.Value).GetDataReader();


                    if (headerAdapter.Read())
                    {
                        instance = new CotizarInstance();
                        instance.detalles = new List<CotizacionDetallesCobertura>();
                        var h = new CotizacionHeader();

                        foreach (var i in h.GetType().GetProperties())
                        {
                            try
                            {
                                var val = headerAdapter[i.Name.ToUpper()];

                                if (val != null)
                                    i.SetValue(h, Convert.ChangeType(val, i.PropertyType));
                            }
                            catch (Exception) { }
                        }

                        instance.header = h;

                        while (detallesAdapter.Read())
                        {
                            CotizacionDetallesCobertura cob = new CotizacionDetallesCobertura();

                            foreach (var i in cob.GetType().GetProperties())
                            {
                                try
                                {
                                    var val = detallesAdapter[i.Name.ToUpper()];

                                    if (val != null)
                                        i.SetValue(cob, Convert.ChangeType(val, i.PropertyType));
                                }
                                catch (Exception e) { }
                            }

                            instance.detalles.Add(cob);
                        }

                        //h.afiliado = headerAdapter["AFILIADO"].ToString();
                        //h.codigo = Convert.ToInt32(headerAdapter["CODIGO"].ToString());
                        //h.nom_ase = headerAdapter["NOM_ASE"].ToString();
                        //h.sexo = headerAdapter["SEXO"].ToString();
                        //h.tip_ase = headerAdapter["TIP_ASE"].ToString();
                        //h.num_tel = Convert.ToInt32(headerAdapter["NUM_TEL"]);
                        //h.edad = Convert.ToInt32(headerAdapter["EDAD"]);
                        //h.afiliado = headerAdapter["AFILIADO"];
                        //h.afiliado = headerAdapter["AFILIADO"];

                        return instance;
                    }

                }
            }


            return null;
        }
        public int validaRequiereReclamacion(string cdperson, string cobertura, string periodo, string prestador)
        {
            var result = 0;
            try
            {
                using (var conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand command = conn.CreateCommand())
                    {
                        command.BindByName = true;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = pkgprogramas + ".VALIDA_REQ_RECLAMACION";
                        command.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = Convert.ToInt32(cdperson);
                        command.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = periodo;
                        command.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = Convert.ToInt32(cobertura);
                        command.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = Convert.ToInt32(prestador);

                        var header = command.Parameters.Add("P_RESUL", OracleDbType.RefCursor);
                        header.Direction = ParameterDirection.Output;


                        command.ExecuteNonQuery();

                        OracleDataReader headerAdapter = ((OracleRefCursor)header.Value).GetDataReader();



                        if (headerAdapter.Read())
                        {

                            result = Convert.ToInt32(headerAdapter["EXISTE"].ToString());


                        }

                    }
                }
            }
            catch (Exception E)
            {

                throw new Exception(E.Message);
            }




            return result;
        }

        public int validaRequiereReclamacionSegTel(string cdperson, string cobertura, string periodo, string prestador)
        {
            var result = 0;
            try
            {
                using (var conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand command = conn.CreateCommand())
                    {
                        command.BindByName = true;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = pkgprogramas + ".VALIDA_REQ_RECLAMACION_SEG_TEL";
                        command.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = Convert.ToInt32(cdperson);
                        command.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = periodo;
                        command.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = Convert.ToInt32(cobertura);
                        command.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = Convert.ToInt32(prestador);

                        var header = command.Parameters.Add("P_RESUL", OracleDbType.RefCursor);
                        header.Direction = ParameterDirection.Output;


                        command.ExecuteNonQuery();

                        OracleDataReader headerAdapter = ((OracleRefCursor)header.Value).GetDataReader();



                        if (headerAdapter.Read())
                        {

                            result = Convert.ToInt32(headerAdapter["EXISTE"].ToString());


                        }

                    }
                }
            }
            catch (Exception E)
            {

                throw new Exception(E.Message);
            }




            return result;
        }

        public void GuardarRegistroEncuentro(RegistroEncuentro reg)
        {
            OracleTransaction objTran = null;
            OracleConnection conn = new OracleConnection(oraConn);
            try
            {


                conn.Open();
                objTran = conn.BeginTransaction();
                using (OracleCommand com = conn.CreateCommand())
                {
                    com.Transaction = objTran;
                    com.BindByName = true;
                    com.CommandType = CommandType.StoredProcedure;
                    //if (reg.Id > 0)
                    //{
                    //    com.CommandText = pkgprogramas + ".ELIMINAR_REG_ENCUENTRO";
                    //    com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = reg.Id;
                    //    com.ExecuteNonQuery();
                    //    com.Parameters.Clear();
                    //}

                    foreach (var prop in reg.GetType().GetProperties())
                    {
                        var name = prop.Name;
                        var val = prop.GetValue(reg);

                        if (prop.GetCustomAttributes(false).OfType<IgnoreField>().Count() > 0)
                            continue;

                        try
                        {
                            var parameter = MapPropertyOfType("P_", com.Parameters, prop, reg);

                            System.Diagnostics.Debug.WriteLine(parameter.ParameterName + ":" + parameter.Value.ToString());
                        }
                        catch (Exception)
                        {
                            // throw e;
                        }

                    }


                    com.CommandText = pkgprogramas + ".GUARDAR_REGISTRO_ENCUENTRO";

                    com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Direction = ParameterDirection.InputOutput;
                    com.Parameters["P_ID_REG"].Value = reg.Id;
                    com.ExecuteNonQuery();
                    var result = com.Parameters["P_ID_REG"];
                    var idRegistro = Convert.ToInt32(result.Value.ToString());

                    com.Parameters.Clear();
                    string peri = reg.periodo;
                    if (peri.ToString().Length == 5)
                    {
                        peri = "0" + peri;
                    }
                    int cobertura = 0;
                    if (reg.especialidad == "NEFROLOGIA")
                    {
                        cobertura = 997480;
                    }
                    if (reg.especialidad == "MEDICO_DIABETOLOGO")
                    {
                        cobertura = 954117;
                    }
                    if (reg.especialidad == "CARDIOLOGO")
                    {
                        cobertura = 997471;
                    }
                    if (reg.especialidad == "MEDICO_GENERAL")
                    {
                        cobertura = 954103;
                    }
                    if (reg.especialidad == "MEDICINA_INTERNA")
                    {
                        cobertura = 997479;
                    }


                    if (reg.especialidad == "MEDICO_FAMILIAR")
                    {
                        cobertura = 997494;
                    }
                    if (reg.especialidad == "ENDOCRINOLOGO")
                    {
                        cobertura = 997474;
                    }
                    if (reg.num_autorizacion == null)
                    {

                        com.CommandText = pkgprogramas + ".UPDATE_AUTO_REG_ENC_PLURI"; //UPDATE_AUTO_REG_ENC_PLURI
                        com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                        com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = cobertura;//mendicina interna
                        com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                        // com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;
                        com.ExecuteNonQuery();

                    }
                    else
                    {
                        if (reg.num_autorizacion.Contains("-"))
                        {
                            com.CommandText = pkgprogramas + ".UPDATE_AUTO_REG_ENC";
                        }
                        else
                        {
                            com.CommandText = pkgprogramas + ".UPDATE_PREAUTO_REG_ENC";
                        }

                        //UPDATE_AUTO_REG_ENC_PLURI
                        com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                        com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = cobertura;//mendicina interna
                        com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                        com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;
                        com.ExecuteNonQuery();
                    }


                    if (idRegistro > 0)
                    {


                        if (reg.diagnosticos != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_DIAGNOSTICO_REG_ENC";

                            foreach (var diagnostico in reg.diagnosticos)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Varchar2).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = diagnostico.descripcion;
                                com.Parameters.Add("P_FECHA", OracleDbType.Date).Value = DateTime.Parse(diagnostico.fecha);
                                com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "N";

                                com.ExecuteNonQuery();
                            }
                        }

                    }
                    objTran.Commit();
                    conn.Close();
                }

            }
            catch (Exception ex)
            {
                objTran.Rollback();
                conn.Close();

                SendMail(ConfigurationManager.AppSettings["to"], "Error GuardarRegistroEncuentro()", $"Error.: [{ex.Message}] Data.: [{JsonConvert.SerializeObject(reg)}]", "");

            }

        }

        public void GuardarSeguimientoTelefonico(SeguimientoTelefonico reg)
        {
            OracleTransaction objTran = null;
            OracleConnection conn = new OracleConnection(oraConn);
            try
            {


                conn.Open();
                objTran = conn.BeginTransaction();
                using (OracleCommand com = conn.CreateCommand())
                {
                    com.Transaction = objTran;
                    com.BindByName = true;
                    com.CommandType = CommandType.StoredProcedure;
                    //if (reg.Id > 0)
                    //{
                    //    com.CommandText = pkgprogramas + ".ELIMINAR_REG_ENCUENTRO";
                    //    com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = reg.Id;
                    //    com.ExecuteNonQuery();
                    //    com.Parameters.Clear();
                    //}

                    //foreach (var prop in reg.GetType().GetProperties())
                    //{
                    //    var name = prop.Name;
                    //    var val = prop.GetValue(reg);

                    //    if (prop.GetCustomAttributes(false).OfType<IgnoreField>().Count() > 0)
                    //        continue;

                    //    try
                    //    {
                    //        var parameter = MapPropertyOfType("P_", com.Parameters, prop, reg);

                    //        System.Diagnostics.Debug.WriteLine(parameter.ParameterName + ":" + parameter.Value.ToString());
                    //    }
                    //    catch (Exception)
                    //    {
                    //        // throw e;
                    //    }

                    //}



                    com.CommandText = pkgprogramas + ".GUARDAR_SEGUIMIENTO_TELEFONICO";


                    com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = reg.periodo;
                    com.Parameters.Add("P_AFILIADO", OracleDbType.Varchar2).Value = reg.afiliado;
                    com.Parameters.Add("P_TIPO_REGISTRO", OracleDbType.Varchar2).Value = reg.tipo_registro;
                    com.Parameters.Add("P_CEDULA", OracleDbType.Varchar2).Value = reg.cedula;
                    com.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2).Value = reg.nombre;
                    com.Parameters.Add("P_PRESION_SISTOLICA", OracleDbType.Int64).Value = reg.presion_sistolica;
                    com.Parameters.Add("P_PRESION_DIASTOLICA", OracleDbType.Int64).Value = reg.presion_diastolica;
                    com.Parameters.Add("P_PESO_KG", OracleDbType.Int64).Value = reg.peso_kg;
                    com.Parameters.Add("P_PULGADAS", OracleDbType.Int64).Value = reg.pulgadas;
                    com.Parameters.Add("P_PERIMETRO_ABDOMINAL", OracleDbType.Int64).Value = reg.perimetro_abdominal;
                    com.Parameters.Add("P_PERIMETRO_CADERA", OracleDbType.Int64).Value = reg.perimetro_cadera;
                    com.Parameters.Add("P_TALLA_PIES_PULGADAS", OracleDbType.Int64).Value = reg.talla_pies_pulgadas;
                    com.Parameters.Add("P_GLICEMIA_DE_AYUNO", OracleDbType.Int64).Value = reg.glicemia_de_ayuno;
                    com.Parameters.Add("P_GLICEMIA_POS_PRANDIAL", OracleDbType.Int64).Value = reg.glicemia_pos_prandial;
                    com.Parameters.Add("P_FECHA_SERVICIO", OracleDbType.Date).Value = reg.fecha_servicio != null ? (object)DateTime.Parse(reg.fecha_servicio.ToString()) : DBNull.Value;

                    com.Parameters.Add("P_TIEMPO_SERVICIO", OracleDbType.Varchar2).Value = reg.tiempo_servicio;
                    com.Parameters.Add("P_ESPECIALIDAD", OracleDbType.Varchar2).Value = reg.especialidad;
                    com.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = reg.usuario;
                    com.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = reg.prestador;
                    com.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = reg.otros_comentarios;

                    com.Parameters.Add("P_MEDICAMENTO", OracleDbType.Varchar2).Value = reg.Medicamento;
                    com.Parameters.Add("P_MEDICAMENTOS_NO_RECETADO", OracleDbType.Varchar2).Value = reg.Medicamentos_no_recetados;
                    com.Parameters.Add("P_EXPLIQUE_NO_RECETADOS", OracleDbType.Varchar2).Value = reg.explique_no_recetados;
                    com.Parameters.Add("P_EXPLIQUE_PROBLEMAS", OracleDbType.Varchar2).Value = reg.explique_problemas;


                    com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Direction = ParameterDirection.InputOutput;
                    com.Parameters["P_ID_REG"].Value = reg.Id;
                    com.ExecuteNonQuery();
                    var result = com.Parameters["P_ID_REG"];
                    var idRegistro = Convert.ToInt32(result.Value.ToString());

                    com.Parameters.Clear();
                    string peri = reg.periodo;
                    if (peri.ToString().Length == 5)
                    {
                        peri = "0" + peri;
                    }
                    int cobertura = 0;
                    if (reg.especialidad == "NEFROLOGIA")
                    {
                        cobertura = 997480;
                    }
                    if (reg.especialidad == "MEDICO_DIABETOLOGO")
                    {
                        cobertura = 954117;
                    }
                    if (reg.especialidad == "CARDIOLOGO")
                    {
                        cobertura = 997471;
                    }
                    if (reg.especialidad == "MEDICO_GENERAL")
                    {
                        cobertura = 954103;
                    }
                    if (reg.especialidad == "MEDICO_FAMILIAR")
                    {
                        cobertura = 997494;
                    }
                    if (reg.especialidad == "ENDOCRINOLOGO")
                    {
                        cobertura = 997474;
                    }
                    if (reg.num_autorizacion == null)
                    {
                        com.CommandText = pkgprogramas + ".UPDATE_AUTO_SEG_TEL_PLURI"; //UPDATE_AUTO_REG_ENC_PLURI
                        com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                        com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = 9093279;//mendicina interna
                        com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                        // com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;
                        com.ExecuteNonQuery();

                    }
                    else
                    {
                        if (reg.num_autorizacion.Contains("-"))
                        {
                            com.CommandText = pkgprogramas + ".UPDATE_AUTO_SEG_TEL";
                        }
                        else
                        {
                            com.CommandText = pkgprogramas + ".UPDATE_PREAUTO_SEG_TEL";
                        }

                        //UPDATE_AUTO_REG_ENC_PLURI
                        com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                        com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = 9093279;//mendicina interna
                        com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                        com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;
                        com.ExecuteNonQuery();
                    }


                    if (idRegistro > 0)
                    {
                        //BORRAR ACTIVIDAD FISICA
                        com.CommandText = pkgprogramas + ".BORRAR_ACTIVIDAD_SEG_TEL";

                        com.Parameters.Clear();
                        com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        //BORRAR SITUACIONES
                        com.CommandText = pkgprogramas + ".BORRAR_SITUACIONES_SEG_TEL";

                        com.Parameters.Clear();
                        com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        //BORRAR ALIMENTOS
                        com.CommandText = pkgprogramas + ".BORRAR_ALIMENTACION_SEG_TEL";

                        com.Parameters.Clear();
                        com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();


                        //borrando los sentimientos ESAS
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_SEG_TEL_ESAS";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.escalaEsas != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_ESAS_SEG_TEL_P";

                            foreach (var esas in reg.escalaEsas)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                // com.Parameters.Add("P_CODIGO", OracleDbType.Varchar2).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = esas.descripcion;
                                com.Parameters.Add("P_VALOR", OracleDbType.Varchar2).Value = esas.valor;


                                com.ExecuteNonQuery();
                            }
                        }



                        if (reg.diagnosticos != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_ACTIVIDAD_FIC_SEG_TEL";

                            foreach (var diagnostico in reg.diagnosticos)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Int64).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = diagnostico.descripcion;
                                com.Parameters.Add("P_FRECUENCIA", OracleDbType.Varchar2).Value = diagnostico.fecha;
                                com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "N";

                                com.ExecuteNonQuery();
                            }
                        }
                        if (reg.diagnosticosPaliativo != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_DIAGNOSTICO_REG_ENC_P";

                            foreach (var diagnostico in reg.diagnosticosPaliativo)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Varchar2).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = diagnostico.descripcion;
                                com.Parameters.Add("P_FECHA", OracleDbType.Varchar2).Value = diagnostico.fecha;
                                com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "L"; // L =Paliativo

                                com.ExecuteNonQuery();
                            }
                        }

                        if (reg.Situaciones != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_SITUACIONES_SEG_TEL";

                            foreach (var s in reg.Situaciones)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Int64).Value = s.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = s.descripcion;
                                //  com.Parameters.Add("P_FECHA", OracleDbType.Date).Value = DateTime.Parse(s.fecha);
                                com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "N";

                                com.ExecuteNonQuery();
                            }
                        }

                        if (reg.alimentos != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_ALIMENTACION_SEG_TEL";

                            foreach (var s in reg.alimentos)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Int64).Value = s.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = s.descripcion;
                                //com.Parameters.Add("P_FECHA", OracleDbType.Date).Value = DateTime.Parse(s.fecha);
                                com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "N";

                                com.ExecuteNonQuery();
                            }
                        }

                    }
                    objTran.Commit();
                    conn.Close();
                }

            }
            catch (Exception ex)
            {
                objTran.Rollback();
                conn.Close();

                SendMail(ConfigurationManager.AppSettings["to"], "Error GuardarRegistroEncuentro()", $"Error.: [{ex.Message}] Data.: [{JsonConvert.SerializeObject(reg)}]", "");

            }

        }



        public void GuardarRegistroPluripatologico(Pluripatologico reg)
        {
            OracleTransaction objTran = null;
            OracleParameter result = null;
            int idRegistro = 0;
            OracleConnection conn = new OracleConnection(oraConn);
            try
            {



                conn.Open();
                objTran = conn.BeginTransaction();
                using (OracleCommand com = conn.CreateCommand())
                {
                    com.BindByName = true;
                    com.CommandType = CommandType.StoredProcedure;
                    com.Transaction = objTran;
                    if (reg.Id > 0)
                    {
                        foreach (var prop in reg.GetType().GetProperties())
                        {
                            if (prop.GetCustomAttributes(false).OfType<IgnoreField>().Count() > 0)
                                continue;

                            try
                            {
                                var parameter = MapPropertyOfType("P_", com.Parameters, prop, reg);
                                // System.Diagnostics.Debug.WriteLine(parameter.ParameterName + ":" + parameter.Value.ToString());
                            }
                            catch (Exception e)
                            {
                                throw e;
                            }

                        }
                        //com.CommandText = pkgprogramas + ".ELIMINAR_REG_PLURIPTG"; 
                        com.CommandText = pkgprogramas + ".ACTUALIZA_REGISTRO_PLURIPLG";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = reg.Id;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();
                        idRegistro = reg.Id;
                        string peri = reg.periodo;
                        if (peri.ToString().Length == 5)
                        {
                            peri = "0" + peri;
                        }

                        int cobertura = 997479; //mendicina interna

                        if (reg.especialidad == "MEDICO")
                        {
                            cobertura = 9095387;
                        }
                        if (reg.especialidad == "CONSEJERO_ESPIRITUAL")
                        {
                            cobertura = 9095391;
                        }
                        if (reg.especialidad == "ENFERMERIA")
                        {
                            cobertura = 9095388;
                        }
                        if (reg.especialidad == "DIABETOLOGIA")
                        {
                            cobertura = 954117;
                        }
                        if (reg.especialidad == "DIABETOLOGO")
                        {
                            cobertura = 954117;
                        }
                        if (reg.especialidad == "CARDIOLOGIA")
                        {
                            cobertura = 997471;
                        }
                        if (reg.especialidad == "CARDIOLOGO")
                        {
                            cobertura = 997471;
                        }


                        if (reg.especialidad == "PSICOLOGO")
                        {
                            cobertura = 9095390;
                        }
                        if (reg.especialidad == "TRABAJADOR_SOCIAL")
                        {
                            cobertura = 9095389;
                        }
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".UPDATE_AUTO_REG_ENC_PLURI";
                        com.Parameters.Clear();
                        com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                        com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = cobertura;
                        com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                        //  com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;

                        com.ExecuteNonQuery();

                    }

                    else
                    {

                        foreach (var prop in reg.GetType().GetProperties())
                        {
                            if (prop.GetCustomAttributes(false).OfType<IgnoreField>().Count() > 0)
                                continue;

                            try
                            {
                                var parameter = MapPropertyOfType("P_", com.Parameters, prop, reg);
                                // System.Diagnostics.Debug.WriteLine(parameter.ParameterName + ":" + parameter.Value.ToString());
                            }
                            catch (Exception e)
                            {
                                throw e;
                            }

                        }

                        com.CommandText = pkgprogramas + ".GUARDAR_REGISTRO_PLURIPLG";

                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Direction = ParameterDirection.Output;
                        com.Parameters.Add("P_FECHA_SERVICIO", OracleDbType.Date).Value = reg.fecha_servicio;
                        com.ExecuteNonQuery();
                        result = com.Parameters["P_ID_REG"];
                        idRegistro = Convert.ToInt32(result.Value.ToString());

                        string peri = reg.periodo;
                        if (peri.ToString().Length == 5)
                        {
                            peri = "0" + peri;
                        }

                        int cobertura = 997479; //mendicina interna

                        if (reg.especialidad == "MEDICO")
                        {
                            cobertura = 9095387;
                        }
                        if (reg.especialidad == "CONSEJERO_ESPIRITUAL")
                        {
                            cobertura = 9095391;
                        }
                        if (reg.especialidad == "ENFERMERIA")
                        {
                            cobertura = 9095388;
                        }


                        if (reg.especialidad == "PSICOLOGO")
                        {
                            cobertura = 9095390;
                        }
                        if (reg.especialidad == "TRABAJADOR_SOCIAL")
                        {
                            cobertura = 9095389;
                        }
                        if (reg.especialidad == "DIABETOLOGIA")
                        {
                            cobertura = 954117;
                        }
                        if (reg.especialidad == "CARDIOLOGIA")
                        {
                            cobertura = 997471;
                        }

                        if (reg.num_autorizacion == null)
                        {

                            com.Parameters.Clear();
                            com.CommandText = pkgprogramas + ".UPDATE_AUTO_REG_ENC_PLURI";
                            com.Parameters.Clear();
                            com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                            com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = cobertura;//mendicina interna
                            com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                            //  com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;

                            com.ExecuteNonQuery();
                        }
                        else
                        {
                            com.Parameters.Clear();
                            com.CommandText = pkgprogramas + ".UPDATE_AUTO_REG_ENC";
                            com.Parameters.Clear();
                            com.Parameters.Add("P_NUM_PLASTICO", OracleDbType.Int64).Value = reg.afiliado;
                            com.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = cobertura;//mendicina interna
                            com.Parameters.Add("P_PERIODO", OracleDbType.Varchar2).Value = peri;
                            com.Parameters.Add("P_AUTORIZACION", OracleDbType.Varchar2).Value = reg.num_autorizacion;

                            com.ExecuteNonQuery();
                        }

                        com.Parameters.Clear();

                    }



                    if (idRegistro > 0)
                    {
                        //borrando los Medicamentos
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REG_PLURIPTG_MED";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.medicamentos_prescritos != null)
                        {
                            com.CommandText = pkgprogramas + ".INSERT_MEDI_PLURI_SFORCE";

                            foreach (var med in reg.medicamentos_prescritos)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_DIAGNOSTICO", OracleDbType.Varchar2).Value = med.diagnostico;
                                com.Parameters.Add("P_DOSIS", OracleDbType.Int64).Value = Decimal.Parse(med.dosis);
                                com.Parameters.Add("P_FRECUENCIA", OracleDbType.Varchar2).Value = med.frecuencia;
                                com.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2).Value = med.nombre;
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_PRESENTACION", OracleDbType.Varchar2).Value = med.Presentacion;
                                com.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = med.Comentario;
                                com.ExecuteNonQuery();
                            }
                        }

                        //borrando los Diagnosticos 
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REG_PLURIPTG_DIAG_FS";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.diagnosticos != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_DIAGNOSTICO_REG_ENC_P";

                            foreach (var diagnostico in reg.diagnosticos)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Varchar2).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = diagnostico.descripcion;
                                com.Parameters.Add("P_FECHA", OracleDbType.Varchar2).Value = diagnostico.fecha;
                                com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "S";

                                com.ExecuteNonQuery();
                            }
                        }

                        //borrando los Diagnosticos defuncion
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REG_DIAG_DEFUN";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.diagnosticosDefuncion != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_DIAG_DEFUNCION";

                            foreach (var diagnostico in reg.diagnosticosDefuncion)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_CODIGO", OracleDbType.Varchar2).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = diagnostico.descripcion;
                                //  com.Parameters.Add("P_FECHA", OracleDbType.Varchar2).Value = diagnostico.fecha;
                                //  com.Parameters.Add("P_PLURIPTL", OracleDbType.Varchar2).Value = "S";

                                com.ExecuteNonQuery();
                            }
                        }


                        //borrando los sentimientos ESAS
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REG_PLURIPTG_ESAS";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.escalaEsas != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_ESAS_REG_ENC_P";

                            foreach (var esas in reg.escalaEsas)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                // com.Parameters.Add("P_CODIGO", OracleDbType.Varchar2).Value = diagnostico.codigo;
                                com.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = esas.descripcion;
                                com.Parameters.Add("P_VALOR", OracleDbType.Varchar2).Value = esas.valor;


                                com.ExecuteNonQuery();
                            }
                        }



                        //borrando el historial de alergias 
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REG_PLURIPTG_ALERG_FS";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.Alergias_historico != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_REG_ENC_ALERGIAS_SF";

                            foreach (var alergia in reg.Alergias_historico)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_TIPOALERGIA", OracleDbType.Varchar2).Value = alergia.tipoalergia;
                                com.Parameters.Add("P_ALERGICOA", OracleDbType.Varchar2).Value = alergia.alergicoa;
                                com.Parameters.Add("P_FECHA", OracleDbType.Varchar2).Value = alergia.fecha;

                                com.ExecuteNonQuery();
                            }
                        }

                        //borrando el historial familiar 
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REG_PLURIPTG_H_FAMI";
                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = idRegistro;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();

                        if (reg.Familiar_historico != null)
                        {
                            com.CommandText = pkgprogramas + ".AGREGAR_REG_HISTORIAL_FAMILIAR";

                            foreach (var alergia in reg.Familiar_historico)
                            {
                                com.Parameters.Clear();
                                string[] diag = alergia.diagnostico.Split('-');
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_PARENTESCO", OracleDbType.Varchar2).Value = alergia.parentesco;
                                com.Parameters.Add("P_DIAGNOSTICO", OracleDbType.Varchar2).Value = diag[0].Trim(); //alergia.diagnostico;
                                com.Parameters.Add("P_FALLECIDO", OracleDbType.Varchar2).Value = alergia.fallecido;
                                com.Parameters.Add("P_CAUSA", OracleDbType.Varchar2).Value = alergia.causa;

                                com.ExecuteNonQuery();
                            }
                        }


                        //borrando los referimientos
                        com.Parameters.Clear();
                        com.CommandText = pkgprogramas + ".ELIMINAR_REF_PLURI_SFORCE";
                        com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = reg.Id;
                        com.ExecuteNonQuery();
                        com.Parameters.Clear();


                        if (reg.referimiento != null)
                        {

                            com.CommandText = pkgprogramas + ".GUARDAR_REF_PLURI_SFORCE";

                            foreach (var referimiento in reg.referimiento)
                            {
                                com.Parameters.Clear();
                                com.Parameters.Add("P_ID_REGISTRO", OracleDbType.Int64).Value = idRegistro;
                                com.Parameters.Add("P_REFERIMIENTO", OracleDbType.Varchar2).Value = referimiento.referimiento;
                                com.Parameters.Add("P_CONTRAREFERIMIENTO", OracleDbType.Varchar2).Value = referimiento.contrareferimiento;


                                com.ExecuteNonQuery();
                            }

                        }
                    }

                    objTran.Commit();
                    conn.Close();
                }

            }
            catch (Exception e)
            {
                objTran.Rollback();
                conn.Close();
                SendMail(ConfigurationManager.AppSettings["to"], "Error GuardarRegistroPluripatologico()", $"Error.: [{e.Message}] Data.: [{JsonConvert.SerializeObject(reg)}]", "");
                throw e;
            }
        }


        public List<MedicamentoPluri> detalles_Medicamentos(string categoria)
        {
            try
            {
                List<MedicamentoPluri> result = new List<MedicamentoPluri>();
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        conn.Open();
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".DETALLES_MED_PLURIPATOLOGICO";
                        com.Parameters.Add("P_CATEGORIA", OracleDbType.Varchar2).Value = categoria;
                        var output = com.Parameters.Add("P_OUT_MEDS", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        var r = ((OracleRefCursor)output.Value).GetDataReader();
                        if (r.HasRows)
                        {
                            while (r.Read())
                            {
                                var reg = new MedicamentoPluri()
                                {
                                    id = int.Parse(r["ID"].ToString()),
                                    descripcion = r["DESCRIPCION"].ToString()
                                };
                                result.Add(reg);

                            }
                        }


                        conn.Close();

                        return result;

                    }
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public List<LineaDeTiempo> ConsultaLineaDeTiempo(string plastico, string anio, string prestador)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_LINEA_TIEMPO";
                        com.Parameters.Add("P_AFILIADO", OracleDbType.Varchar2).Value = plastico;
                        com.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                        com.Parameters.Add("P_PRESTADOR", OracleDbType.Int32).Value = prestador;
                        var output = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        //var cursor = (OracleDataReader)output.Value;
                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        if (cursor.HasRows)
                        {
                            while (cursor.Read())
                            {
                                string periodo = cursor["PERIODO"].ToString();

                                var mes = periodo.Substring(0, periodo.Length - anio.Length);

                                var linea = new LineaDeTiempo()
                                {
                                    idRegistro = Convert.ToInt32(cursor["ID"].ToString()),
                                    mes = Convert.ToInt32(mes),
                                    tipo = cursor["TIPO_REGISTRO"].ToString(),
                                    especialidad = cursor["ESPECIALIDAD"].ToString(),
                                    anio = Convert.ToInt32(cursor["ANIO"].ToString())
                                };

                                meses.Add(linea);
                            }


                            using (OracleCommand com2 = conn.CreateCommand())
                            {
                                com2.BindByName = true;
                                com2.CommandType = CommandType.StoredProcedure;
                                com2.CommandText = pkgprogramas + ".CONSULTA_PERIODO_PEN";
                                com2.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                                com2.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                                com2.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                                var output2 = com2.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                                output2.Direction = ParameterDirection.Output;

                                com2.ExecuteNonQuery();
                                var cursor2 = ((OracleRefCursor)output2.Value).GetDataReader();

                                if (cursor2.HasRows)
                                {
                                    while (cursor2.Read())
                                    {
                                        string periodo2 = cursor2["PERIODO"].ToString();

                                        var mes2 = periodo2.Substring(0, periodo2.Length - anio.Length);
                                        var especialidad = cursor2["COBERTURA"].ToString();
                                        var autorizacion = cursor2["NUM_AUTORIZACION"].ToString();
                                        var existe = false;
                                        foreach (LineaDeTiempo T in meses)
                                        {
                                            if (T.mes == Convert.ToInt32(mes2))
                                            {
                                                T.Pendiente = true;
                                                existe = true;
                                            }
                                        }


                                        var linea = new LineaDeTiempo()
                                        {
                                            idRegistro = 0,
                                            mes = Convert.ToInt32(mes2),
                                            tipo = "",
                                            especialidad = especialidad,
                                            anio = Convert.ToInt32(anio),
                                            Pendiente = true
                                        };
                                        if (existe == false)
                                        {
                                            meses.Add(linea);
                                        }


                                    }
                                }
                            }



                            conn.Close();
                            return meses;
                        }
                        else
                        {
                            using (OracleCommand com2 = conn.CreateCommand())
                            {
                                com2.BindByName = true;
                                com2.CommandType = CommandType.StoredProcedure;
                                com2.CommandText = pkgprogramas + ".CONSULTA_PERIODO_PEN";
                                com2.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                                com2.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                                com2.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                                var output2 = com2.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                                output2.Direction = ParameterDirection.Output;

                                com2.ExecuteNonQuery();
                                var cursor2 = ((OracleRefCursor)output2.Value).GetDataReader();

                                if (cursor2.HasRows)
                                {
                                    while (cursor2.Read())
                                    {
                                        string periodo2 = cursor2["PERIODO"].ToString();

                                        var mes2 = periodo2.Substring(0, periodo2.Length - anio.Length);
                                        var especialidad = cursor2["COBERTURA"].ToString();
                                        var autorizacion = cursor2["NUM_AUTORIZACION"].ToString();



                                        var linea = new LineaDeTiempo()
                                        {
                                            idRegistro = 0,
                                            mes = Convert.ToInt32(mes2),
                                            tipo = "",
                                            especialidad = especialidad,
                                            anio = Convert.ToInt32(anio),
                                            Pendiente = true
                                        };

                                        meses.Add(linea);


                                    }
                                }
                            }

                        }
                        conn.Close();
                        throw new Exception();
                    }
                }
            }
            catch (Exception e)
            {
                return meses;
            }
        }
        public List<LineaDeTiempo> ConsultaLineaDeTiempoSegTel(string plastico, string anio, string prestador)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_LINEA_TIEMPO_SEG_TEL";
                        com.Parameters.Add("P_AFILIADO", OracleDbType.Varchar2).Value = plastico;
                        com.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                        com.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;

                        var output = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        //var cursor = (OracleDataReader)output.Value;
                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        if (cursor.HasRows)
                        {
                            while (cursor.Read())
                            {
                                string periodo = cursor["PERIODO"].ToString();

                                var mes = periodo.Substring(0, periodo.Length - anio.Length);

                                var linea = new LineaDeTiempo()
                                {
                                    idRegistro = Convert.ToInt32(cursor["ID"].ToString()),
                                    mes = Convert.ToInt32(mes),
                                    tipo = cursor["TIPO_REGISTRO"].ToString(),
                                    especialidad = cursor["ESPECIALIDAD"].ToString(),
                                    anio = Convert.ToInt32(cursor["ANIO"].ToString())
                                };

                                meses.Add(linea);
                            }


                            using (OracleCommand com2 = conn.CreateCommand())
                            {
                                com2.BindByName = true;
                                com2.CommandType = CommandType.StoredProcedure;
                                com2.CommandText = pkgprogramas + ".CONSULTA_PERIODO_PEN_SEG_TEL";
                                com2.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                                com2.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                                com2.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                                var output2 = com2.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                                output2.Direction = ParameterDirection.Output;

                                com2.ExecuteNonQuery();
                                var cursor2 = ((OracleRefCursor)output2.Value).GetDataReader();

                                if (cursor2.HasRows)
                                {
                                    while (cursor2.Read())
                                    {
                                        string periodo2 = cursor2["PERIODO"].ToString();

                                        var mes2 = periodo2.Substring(0, periodo2.Length - anio.Length);
                                        var especialidad = cursor2["COBERTURA"].ToString();
                                        var autorizacion = cursor2["NUM_AUTORIZACION"].ToString();
                                        var existe = false;
                                        foreach (LineaDeTiempo T in meses)
                                        {
                                            if (T.mes == Convert.ToInt32(mes2) && T.especialidad == especialidad)
                                            {
                                                T.Pendiente = true;
                                                existe = true;
                                            }
                                        }


                                        var linea = new LineaDeTiempo()
                                        {
                                            idRegistro = 0,
                                            mes = Convert.ToInt32(mes2),
                                            tipo = "",
                                            especialidad = especialidad,
                                            anio = Convert.ToInt32(anio),
                                            Pendiente = true,
                                            Nuevo = true
                                        };
                                        if (existe == false)
                                        {
                                            meses.Add(linea);
                                        }


                                    }
                                }
                            }



                            conn.Close();
                            return meses;
                        }
                        else
                        {
                            using (OracleCommand com2 = conn.CreateCommand())
                            {
                                com2.Parameters.Clear();
                                com2.BindByName = true;
                                com2.CommandType = CommandType.StoredProcedure;
                                com2.CommandText = pkgprogramas + ".CONSULTA_PERIODO_PEN_SEG_TEL";
                                com2.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                                com2.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                                com2.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                                var output2 = com2.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                                output2.Direction = ParameterDirection.Output;

                                com2.ExecuteNonQuery();
                                var cursor2 = ((OracleRefCursor)output2.Value).GetDataReader();

                                if (cursor2.HasRows)
                                {
                                    while (cursor2.Read())
                                    {
                                        string periodo2 = cursor2["PERIODO"].ToString();

                                        var mes2 = periodo2.Substring(0, periodo2.Length - anio.Length);
                                        var especialidad = cursor2["COBERTURA"].ToString();
                                        var autorizacion = cursor2["NUM_AUTORIZACION"].ToString();



                                        var linea = new LineaDeTiempo()
                                        {
                                            idRegistro = 0,
                                            mes = Convert.ToInt32(mes2),
                                            tipo = "",
                                            especialidad = especialidad,
                                            anio = Convert.ToInt32(anio),
                                            Pendiente = true,
                                            Nuevo = true
                                        };

                                        meses.Add(linea);
                                        //foreach (LineaDeTiempo T in meses)
                                        //{
                                        //    if (T.mes == Convert.ToInt32(mes2))
                                        //    {
                                        //        T.Pendiente = true;

                                        //    }
                                        //}

                                    }
                                }
                            }

                        }
                        conn.Close();
                        throw new Exception();
                    }
                }
            }
            catch (Exception e)
            {
                return meses;
            }
        }

        public List<LineaDeTiempoPendiente> ConsultaLineaDeTiempoPendiente(string plastico, string anio, string mes, string prestador)
        {
            List<LineaDeTiempoPendiente> meses = new List<LineaDeTiempoPendiente>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {

                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_PERIODO_PEN";
                        com.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                        com.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                        com.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                        var output2 = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output2.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();
                        var cursor2 = ((OracleRefCursor)output2.Value).GetDataReader();

                        if (cursor2.HasRows)
                        {
                            while (cursor2.Read())
                            {
                                string periodo2 = cursor2["PERIODO"].ToString();
                                var mes2 = periodo2.Substring(0, periodo2.Length - anio.Length);


                                if (mes == Convert.ToInt32(mes2).ToString() || mes == "0")
                                {
                                    meses.Add(new LineaDeTiempoPendiente
                                    {
                                        listaPendiente = cursor2["COBERTURA"].ToString(),
                                        mes = Convert.ToInt32(mes2),
                                        autorizacion = cursor2["NUM_AUTORIZACION"].ToString(),
                                        ANIO = Convert.ToInt32(anio)

                                    });
                                }




                            }
                        }




                        conn.Close();
                        return meses;
                    }


                }
            }
            catch (Exception e)
            {
                return meses;
            }
        }
        public List<LineaDeTiempoPendiente> ConsultaLineaDeTiempoPendienteSegTel(string plastico, string anio, string mes, string prestador)
        {
            List<LineaDeTiempoPendiente> meses = new List<LineaDeTiempoPendiente>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {

                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_PERIODO_PEN_SEG_TEL";
                        com.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                        com.Parameters.Add("P_ANIO", OracleDbType.Varchar2).Value = anio;
                        com.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                        var output2 = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output2.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();
                        var cursor2 = ((OracleRefCursor)output2.Value).GetDataReader();

                        if (cursor2.HasRows)
                        {
                            while (cursor2.Read())
                            {
                                string periodo2 = cursor2["PERIODO"].ToString();
                                var mes2 = periodo2.Substring(0, periodo2.Length - anio.Length);


                                if (mes == Convert.ToInt32(mes2).ToString() || mes == "0")
                                {
                                    meses.Add(new LineaDeTiempoPendiente
                                    {
                                        listaPendiente = cursor2["COBERTURA"].ToString(),
                                        mes = Convert.ToInt32(mes2),
                                        autorizacion = cursor2["NUM_AUTORIZACION"].ToString()
                                        ,
                                        ANIO = Convert.ToInt32(anio)
                                    });
                                }




                            }
                        }




                        conn.Close();
                        return meses;
                    }


                }
            }
            catch (Exception e)
            {
                return meses;
            }
        }

        public RegistroEncuentro CONSULTA_REG_ENCUENTRO_ULT(string cedula)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_REG_ENCUENTRO_ULT";

                        com.Parameters.Add("P_CEDULA", OracleDbType.Varchar2).Value = cedula;

                        var output = com.Parameters.Add("P_REG_ENC", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        var outputDiagnosticos = com.Parameters.Add("P_DIAG_REG_ENC", OracleDbType.RefCursor);
                        outputDiagnosticos.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        RegistroEncuentro reg = new RegistroEncuentro();
                        reg.medicos = new List<MedicoEncuentro>();
                        reg.diagnosticos = new List<DiagnosticoEncuentro>();

                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            MapPropertyToCursorRow<RegistroEncuentro>(reg, cursor, "yyyy-MM-dd");
                        }

                        var cursorDiagnosticos = ((OracleRefCursor)outputDiagnosticos.Value).GetDataReader();

                        while (cursorDiagnosticos.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDiagnosticos["CODIGO"] == null ? "" : cursorDiagnosticos["CODIGO"].ToString();
                            diag.descripcion = cursorDiagnosticos["DESCRIPCION"] == null ? "" : cursorDiagnosticos["DESCRIPCION"].ToString();
                            diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : ((DateTime)cursorDiagnosticos["FECHA"]).ToString("yyyy-MM-dd");


                            reg.diagnosticos.Add(diag);
                        }

                        return reg;

                    }
                }
            }
            catch (Exception e)
            {
                return null;
            }

        }
        public SeguimientoTelefonico CONSULTA_SEG_TEL_ULT(string cedula)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_SEG_TEL_ULT";

                        com.Parameters.Add("P_CEDULA", OracleDbType.Varchar2).Value = cedula;

                        var output = com.Parameters.Add("P_REG_ENC", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        var outputDiagnosticos = com.Parameters.Add("P_DIAG_REG_ENC", OracleDbType.RefCursor);
                        outputDiagnosticos.Direction = ParameterDirection.Output;

                        var outputSituaciones = com.Parameters.Add("P_SITUACIONES_SEG_TEL", OracleDbType.RefCursor);
                        outputSituaciones.Direction = ParameterDirection.Output;

                        var outputAlimentacion = com.Parameters.Add("P_ALIMENTACION_SEG_TEL", OracleDbType.RefCursor);
                        outputAlimentacion.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        SeguimientoTelefonico reg = new SeguimientoTelefonico();
                        reg.medicos = new List<MedicoEncuentro>();
                        reg.diagnosticos = new List<DiagnosticoEncuentro>();
                        reg.alimentos = new List<Alimentos>();
                        reg.Situaciones = new List<Situaciones>();

                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            MapPropertyToCursorRow<SeguimientoTelefonico>(reg, cursor, "yyyy-MM-dd");
                        }

                        var cursorDiagnosticos = ((OracleRefCursor)outputDiagnosticos.Value).GetDataReader();

                        while (cursorDiagnosticos.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDiagnosticos["CODIGO"] == null ? "" : cursorDiagnosticos["CODIGO"].ToString();
                            diag.descripcion = cursorDiagnosticos["DESCRIPCION"] == null ? "" : cursorDiagnosticos["DESCRIPCION"].ToString();
                            diag.fecha = cursorDiagnosticos["FRECUENCIA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();


                            reg.diagnosticos.Add(diag);
                        }


                        var cursorSituaciones = ((OracleRefCursor)outputSituaciones.Value).GetDataReader();

                        while (cursorSituaciones.Read())
                        {
                            Situaciones diag = new Situaciones();

                            diag.codigo = Convert.ToInt32(cursorSituaciones["CODIGO"].ToString());
                            diag.descripcion = cursorSituaciones["DESCRIPCION"] == null ? "" : cursorSituaciones["DESCRIPCION"].ToString();
                            // diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();


                            reg.Situaciones.Add(diag);
                        }


                        var cursorAlimentacion = ((OracleRefCursor)outputAlimentacion.Value).GetDataReader();

                        while (cursorAlimentacion.Read())
                        {
                            Alimentos diag = new Alimentos();

                            diag.codigo = Convert.ToInt32(cursorAlimentacion["CODIGO"].ToString());
                            diag.descripcion = cursorAlimentacion["DESCRIPCION"] == null ? "" : cursorAlimentacion["DESCRIPCION"].ToString();
                            // diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();


                            reg.alimentos.Add(diag);
                        }

                        return reg;

                    }
                }
            }
            catch (Exception e)
            {
                return null;
            }

        }

        public DatosDiagAlert ConsultaDatosDiagAlert(string diagnostico, string plastico, string prestador, string username)
        {

            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".DATOS_DIAG_ALERT";


                        com.Parameters.Add("P_COD_DIAG", OracleDbType.Varchar2).Value = diagnostico;
                        com.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = plastico;
                        com.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;
                        com.Parameters.Add("P_USERNAME", OracleDbType.Varchar2).Value = username;


                        var output = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;
                        var outputTel = com.Parameters.Add("P_TELEFONOS", OracleDbType.RefCursor);
                        outputTel.Direction = ParameterDirection.Output;



                        com.ExecuteNonQuery();

                        DatosDiagAlert reg = new DatosDiagAlert();
                        reg.telefonos = new List<string>();


                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            reg.cedula = cursor["cedula"].ToString();
                            reg.diagnostico = cursor["diagnostico"].ToString();
                            reg.plastico = plastico;
                            reg.prestador = cursor["prestador"].ToString();
                            reg.nombre = cursor["nombre"].ToString();
                            reg.programa = cursor["programa"].ToString();
                            reg.usuario = cursor["usuario"].ToString();
                        }



                        var cursortelefonos = ((OracleRefCursor)outputTel.Value).GetDataReader();

                        var cuenta = 1;
                        while (cursortelefonos.Read())
                        {
                            if (cuenta <= 10)
                            {
                                reg.telefonos.Add(cursortelefonos["telefono"].ToString());
                            }
                            cuenta++;


                        }

                        var mensaje = "";
                        mensaje += "<html><header><style>table, th, td { border: 1px solid black;}</style> </header><body><h4> Candidato para Cuidados Paliativos PGR</h4 ><hr><div class='row'> <table class='table'> <thead style='background-color:lightgrey'> <tr> <th scope = 'col'> Nombre </th >";
                        mensaje += "<th scope='col'>Cedula</th> <th scope = 'col'> Plastico </th>   <th scope='col'>Diagnostico</th>  <th scope = 'col'> Programa </th>  <th scope='col'>Prestador</th>";
                        mensaje += "<th scope = 'col'> Usuario </th>  <th scope = 'col'> Telefono </th >    </tr> </thead> <tbody>  <tr style='border: 1px solid #C00'>";
                        mensaje += " <th scope = 'row'>" + reg.nombre + " </th>";
                        mensaje += "<td>" + reg.cedula + "</td>";
                        mensaje += "<td>" + reg.plastico + "</td>";
                        mensaje += "<td>" + reg.diagnostico + "</td>";
                        mensaje += "<td>" + reg.programa + "</td>";
                        mensaje += "<td>" + reg.prestador + "</td>";
                        mensaje += "<td>" + reg.usuario + "</td>";
                        mensaje += "<td>";
                        foreach (string i in reg.telefonos)
                        {
                            mensaje += i + " | ";
                        }
                        mensaje += "</td>";
                        mensaje += "</tr>";
                        mensaje += "</tbody></table></div></body></html>";

                        SendMailLazosContigo(ConfigurationManager.AppSettings["toContigo"], "Candidato para Cuidados Paliativos PGR", mensaje, "WEB", true);
                        return reg;


                    }
                }
            }
            catch (Exception e)
            {
                return null;
            }

        }


        public RegistroEncuentro ConsultaRegistroEncuentro(int IdRegistro)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_REGISTRO_ENCUENTRO";

                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = IdRegistro;

                        var output = com.Parameters.Add("P_REG_ENC", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        //var outputMedicos = com.Parameters.Add("P_MEDICO_REG_ENC", OracleDbType.RefCursor);
                        //outputMedicos.Direction = ParameterDirection.Output;

                        var outputDiagnosticos = com.Parameters.Add("P_DIAG_REG_ENC", OracleDbType.RefCursor);
                        outputDiagnosticos.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        RegistroEncuentro reg = new RegistroEncuentro();
                        reg.medicos = new List<MedicoEncuentro>();
                        reg.diagnosticos = new List<DiagnosticoEncuentro>();

                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            MapPropertyToCursorRow<RegistroEncuentro>(reg, cursor, "yyyy-MM-dd");
                        }

                        //var cursorMedicos = ((OracleRefCursor)outputMedicos.Value).GetDataReader();

                        //while (cursorMedicos.Read())
                        //{
                        //    MedicoEncuentro med = new MedicoEncuentro();
                        //    MapPropertyToCursorRow<MedicoEncuentro>(med, cursorMedicos, "yyyy-MM-dd");
                        //    reg.medicos.Add(med);

                        //}

                        var cursorDiagnosticos = ((OracleRefCursor)outputDiagnosticos.Value).GetDataReader();

                        //while (cursorDiagnosticos.Read())
                        //{
                        //    DiagnosticoEncuentro diag = new DiagnosticoEncuentro();
                        //    MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos, "yyyy-MM-dd");
                        //    reg.diagnosticos.Add(diag);
                        //}

                        while (cursorDiagnosticos.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDiagnosticos["CODIGO"] == null ? "" : cursorDiagnosticos["CODIGO"].ToString();
                            diag.descripcion = cursorDiagnosticos["DESCRIPCION"] == null ? "" : cursorDiagnosticos["DESCRIPCION"].ToString();
                            diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : ((DateTime)cursorDiagnosticos["FECHA"]).ToString("yyyy-MM-dd");

                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.diagnosticos.Add(diag);
                        }

                        return reg;
                        //if (cursor.HasRows)
                        //{
                        //    while (cursor.Read())
                        //    {
                        //        string periodo = cursor["PERIODO"].ToString();

                        //        var mes = periodo.Substring(0, periodo.Length - anio.Length);

                        //        var linea = new LineaDeTiempo()
                        //        {
                        //            idRegistro = Convert.ToInt32(cursor["ID"].ToString()),
                        //            mes = Convert.ToInt32(mes),
                        //            tipo = cursor["TIPO_REGISTRO"].ToString()

                        //        };

                        //        meses.Add(linea);
                        //    }
                        //    conn.Close();
                        //    return meses;
                        //}
                        //conn.Close();
                    }
                }
            }
            catch (Exception e)
            {
                return null;
            }

        }
        public SeguimientoTelefonico ConsultaSegumientoTelefonico(int IdRegistro)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {
                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_SEGUIMIENTO_TEL";

                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = IdRegistro;

                        var output = com.Parameters.Add("P_REG_ENC", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        //var outputMedicos = com.Parameters.Add("P_MEDICO_REG_ENC", OracleDbType.RefCursor);
                        //outputMedicos.Direction = ParameterDirection.Output;

                        var outputDiagnosticos = com.Parameters.Add("P_DIAG_REG_ENC", OracleDbType.RefCursor);
                        outputDiagnosticos.Direction = ParameterDirection.Output;

                        var outputSituaciones = com.Parameters.Add("P_SITUACIONES_SEG_TEL", OracleDbType.RefCursor);
                        outputSituaciones.Direction = ParameterDirection.Output;

                        var outputAlimentacion = com.Parameters.Add("P_ALIMENTACION_SEG_TEL", OracleDbType.RefCursor);
                        outputAlimentacion.Direction = ParameterDirection.Output;


                        var outputESAS = com.Parameters.Add("P_ESAS_SEG_TEL", OracleDbType.RefCursor);
                        outputAlimentacion.Direction = ParameterDirection.Output;


                        com.ExecuteNonQuery();

                        SeguimientoTelefonico reg = new SeguimientoTelefonico();
                        reg.medicos = new List<MedicoEncuentro>();
                        reg.diagnosticos = new List<DiagnosticoEncuentro>();
                        reg.alimentos = new List<Alimentos>();
                        reg.Situaciones = new List<Situaciones>();
                        reg.escalaEsas = new List<EscalaEsas>();
                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            MapPropertyToCursorRow<SeguimientoTelefonico>(reg, cursor, "yyyy-MM-dd");
                            //reg.otros_comentarios = cursor["comentario"].ToString();
                        }

                        //var cursorMedicos = ((OracleRefCursor)outputMedicos.Value).GetDataReader();

                        //while (cursorMedicos.Read())
                        //{
                        //    MedicoEncuentro med = new MedicoEncuentro();
                        //    MapPropertyToCursorRow<MedicoEncuentro>(med, cursorMedicos, "yyyy-MM-dd");
                        //    reg.medicos.Add(med);

                        //}

                        var cursorDiagnosticos = ((OracleRefCursor)outputDiagnosticos.Value).GetDataReader();

                        //while (cursorDiagnosticos.Read())
                        //{
                        //    DiagnosticoEncuentro diag = new DiagnosticoEncuentro();
                        //    MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos, "yyyy-MM-dd");
                        //    reg.diagnosticos.Add(diag);
                        //}

                        while (cursorDiagnosticos.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDiagnosticos["CODIGO"] == null ? "" : cursorDiagnosticos["CODIGO"].ToString();
                            diag.descripcion = cursorDiagnosticos["DESCRIPCION"] == null ? "" : cursorDiagnosticos["DESCRIPCION"].ToString();
                            diag.fecha = cursorDiagnosticos["FRECUENCIA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();

                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.diagnosticos.Add(diag);
                        }
                        var cursorSituaciones = ((OracleRefCursor)outputSituaciones.Value).GetDataReader();

                        while (cursorSituaciones.Read())
                        {
                            Situaciones diag = new Situaciones();

                            diag.codigo = Convert.ToInt32(cursorSituaciones["CODIGO"].ToString());
                            diag.descripcion = cursorSituaciones["DESCRIPCION"] == null ? "" : cursorSituaciones["DESCRIPCION"].ToString();
                            // diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();


                            reg.Situaciones.Add(diag);
                        }


                        var cursorAlimentacion = ((OracleRefCursor)outputAlimentacion.Value).GetDataReader();

                        while (cursorAlimentacion.Read())
                        {
                            Alimentos diag = new Alimentos();

                            diag.codigo = Convert.ToInt32(cursorAlimentacion["CODIGO"].ToString());
                            diag.descripcion = cursorAlimentacion["DESCRIPCION"] == null ? "" : cursorAlimentacion["DESCRIPCION"].ToString();
                            // diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();


                            reg.alimentos.Add(diag);
                        }

                        var cursorESAS = ((OracleRefCursor)outputESAS.Value).GetDataReader();

                        while (cursorESAS.Read())
                        {
                            EscalaEsas diag = new EscalaEsas();

                            diag.valor = cursorESAS["VALOR"].ToString();
                            diag.descripcion = cursorESAS["DESCRIPCION"] == null ? "" : cursorESAS["DESCRIPCION"].ToString();
                            // diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FRECUENCIA"].ToString();


                            reg.escalaEsas.Add(diag);
                        }


                        return reg;

                    }
                }
            }
            catch (Exception e)
            {
                return null;
            }

        }

        public Pluripatologico CONSULTA_PLURIPATOLOGICO_ULT(string P_CEDULA)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();
            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {

                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_PLURIPATOLOGICO_ULT";

                        com.Parameters.Add("P_CEDULA", OracleDbType.Varchar2).Value = P_CEDULA;

                        var output = com.Parameters.Add("P_REG_PTLG", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        var outputDiagnosticos = com.Parameters.Add("P_DIAG_REG_ENC", OracleDbType.RefCursor);
                        outputDiagnosticos.Direction = ParameterDirection.Output;

                        var outputMedicamento = com.Parameters.Add("P_MED_REG_PTLG", OracleDbType.RefCursor);
                        outputMedicamento.Direction = ParameterDirection.Output;

                        var outputHistorialFamiliar = com.Parameters.Add("P_HF_REG_PTLG", OracleDbType.RefCursor);
                        outputHistorialFamiliar.Direction = ParameterDirection.Output;

                        var outputAlergias = com.Parameters.Add("P_ALERGIAS_REG_PTLG", OracleDbType.RefCursor);
                        outputAlergias.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        Pluripatologico reg = new Pluripatologico();
                        reg.diagnosticos = new List<DiagnosticoEncuentro>();
                        reg.medicamentos_prescritos = new List<MedicamentoPrescritoModel>();
                        reg.Alergias_historico = new List<AlergiasModel>();
                        reg.Familiar_historico = new List<HistorialFamiliarModel>();

                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            MapPropertyToCursorRow<Pluripatologico>(reg, cursor, "yyyy-MM-dd");
                        }

                        var cursorDiagnosticos = ((OracleRefCursor)outputDiagnosticos.Value).GetDataReader();
                        var r = ((OracleRefCursor)outputMedicamento.Value).GetDataReader();
                        var cursorHF = ((OracleRefCursor)outputHistorialFamiliar.Value).GetDataReader();
                        var cursorAlergias = ((OracleRefCursor)outputAlergias.Value).GetDataReader();

                        while (r.Read())
                        {
                            MedicamentoPrescritoModel med = new MedicamentoPrescritoModel();

                            med.diagnostico = r["DIAGNOSTICO"].ToString();
                            med.dosis = r["DOSIS"].ToString();
                            med.frecuencia = r["FRECUENCIA"].ToString();
                            med.nombre = r["NOMBRE"].ToString();
                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.medicamentos_prescritos.Add(med);
                        }

                        while (cursorDiagnosticos.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDiagnosticos["CODIGO"] == null ? "" : cursorDiagnosticos["CODIGO"].ToString();
                            diag.descripcion = cursorDiagnosticos["DESCRIPCION"] == null ? "" : cursorDiagnosticos["DESCRIPCION"].ToString();
                            // diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : ((DateTime)cursorDiagnosticos["FECHA"]).ToString("yyyy-MM-dd");
                            diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FECHA"].ToString();

                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.diagnosticos.Add(diag);
                        }

                        while (cursorHF.Read())
                        {
                            HistorialFamiliarModel hf = new HistorialFamiliarModel();

                            hf.parentesco = cursorHF["PARENTESCO"] == null ? "" : cursorHF["PARENTESCO"].ToString();
                            hf.diagnostico = cursorHF["DIAGNOSTICO"] == null ? "" : cursorHF["DIAGNOSTICO"].ToString();
                            hf.fallecido = cursorHF["FALLECIDO"] == null ? "" : cursorHF["FALLECIDO"].ToString();
                            hf.causa = cursorHF["CAUSA"] == null ? "" : cursorHF["CAUSA"].ToString();
                            reg.Familiar_historico.Add(hf);
                        }

                        while (cursorAlergias.Read())
                        {
                            AlergiasModel alergia = new AlergiasModel();

                            alergia.tipoalergia = cursorAlergias["tipoalergia"] == null ? "" : cursorAlergias["tipoalergia"].ToString();
                            alergia.alergicoa = cursorAlergias["alergicoa"] == null ? "" : cursorAlergias["alergicoa"].ToString();
                            alergia.fecha = cursorAlergias["fecha"] == null ? "" : cursorAlergias["fecha"].ToString();
                            reg.Alergias_historico.Add(alergia);
                        }

                        return reg;
                    }
                }
            }
            catch (Exception e)
            {
                return null;
            }

        }
        public Pluripatologico ConsultaPluripatologico(int IdRegistro)
        {
            List<LineaDeTiempo> meses = new List<LineaDeTiempo>();

            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {

                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_PLURIPATOLOGICO";

                        com.Parameters.Add("P_ID_REG", OracleDbType.Int64).Value = IdRegistro;

                        var output = com.Parameters.Add("P_REG_PTLG", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        var outputReferimiento = com.Parameters.Add("P_REF_PTLG", OracleDbType.RefCursor);
                        outputReferimiento.Direction = ParameterDirection.Output;

                        var outputDiagnosticos = com.Parameters.Add("P_DIAG_REG_ENC", OracleDbType.RefCursor);
                        outputDiagnosticos.Direction = ParameterDirection.Output;

                        var outputMedicamento = com.Parameters.Add("P_MED_REG_PTLG", OracleDbType.RefCursor);
                        outputMedicamento.Direction = ParameterDirection.Output;

                        var outputHistorialFamiliar = com.Parameters.Add("P_HF_REG_PTLG", OracleDbType.RefCursor);
                        outputHistorialFamiliar.Direction = ParameterDirection.Output;

                        var outputAlergias = com.Parameters.Add("P_ALERGIAS_REG_PTLG", OracleDbType.RefCursor);
                        outputAlergias.Direction = ParameterDirection.Output;

                        var outputESAS = com.Parameters.Add("P_ESAS", OracleDbType.RefCursor);
                        outputAlergias.Direction = ParameterDirection.Output;
                        var outputDefuncion = com.Parameters.Add("P_DIAG_DEFUNCION ", OracleDbType.RefCursor);
                        outputAlergias.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();

                        Pluripatologico reg = new Pluripatologico();
                        reg.diagnosticos = new List<DiagnosticoEncuentro>();
                        reg.medicamentos_prescritos = new List<MedicamentoPrescritoModel>();
                        reg.Familiar_historico = new List<HistorialFamiliarModel>();
                        reg.Alergias_historico = new List<AlergiasModel>();
                        reg.referimiento = new List<Referimiento>();
                        reg.escalaEsas = new List<EscalaEsas>();
                        reg.diagnosticosDefuncion = new List<DiagnosticoEncuentro>();
                        var cursorHF = ((OracleRefCursor)outputHistorialFamiliar.Value).GetDataReader();
                        var cursorAlergias = ((OracleRefCursor)outputAlergias.Value).GetDataReader();
                        var cursorESAS = ((OracleRefCursor)outputESAS.Value).GetDataReader();
                        var cursorDefuncion = ((OracleRefCursor)outputDefuncion.Value).GetDataReader();
                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            MapPropertyToCursorRow<Pluripatologico>(reg, cursor, "yyyy-MM-dd");
                            reg.Comentario_Consulta = cursor["COMENTARIO"].ToString();
                            reg.fecha_servicio = cursor["FECHA_SERVICIO"].ToString();
                            reg.opioides = cursor["opioides"].ToString();

                        }

                        var cursorDiagnosticos = ((OracleRefCursor)outputDiagnosticos.Value).GetDataReader();
                        var r = ((OracleRefCursor)outputMedicamento.Value).GetDataReader();

                        while (r.Read())
                        {
                            MedicamentoPrescritoModel med = new MedicamentoPrescritoModel();

                            med.diagnostico = r["DIAGNOSTICO"].ToString();
                            med.dosis = r["DOSIS"].ToString();
                            med.frecuencia = r["FRECUENCIA"].ToString();
                            med.nombre = r["NOMBRE"].ToString();
                            med.Comentario = r["COMENTARIO"].ToString();
                            med.Presentacion = r["PRESENTACION"].ToString();
                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.medicamentos_prescritos.Add(med);
                        }

                        var referim = ((OracleRefCursor)outputReferimiento.Value).GetDataReader();

                        while (referim.Read())
                        {
                            Referimiento med = new Referimiento();


                            med.referimiento = referim["REFERIMIENTO"].ToString();
                            med.contrareferimiento = referim["CONTRAREFERIMIENTO"].ToString();

                            reg.referimiento.Add(med);
                        }



                        while (cursorDiagnosticos.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDiagnosticos["CODIGO"] == null ? "" : cursorDiagnosticos["CODIGO"].ToString();
                            diag.descripcion = cursorDiagnosticos["DESCRIPCION"] == null ? "" : cursorDiagnosticos["DESCRIPCION"].ToString();
                            try
                            {
                                diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FECHA"].ToString(); //((DateTime)cursorDiagnosticos["FECHA"]).ToString("yyyy-MM-dd");

                            }
                            catch (Exception)
                            {
                                diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FECHA"].ToString();


                            }

                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.diagnosticos.Add(diag);
                        }

                        while (cursorDefuncion.Read())
                        {
                            DiagnosticoEncuentro diag = new DiagnosticoEncuentro();

                            diag.codigo = cursorDefuncion["CODIGO"] == null ? "" : cursorDefuncion["CODIGO"].ToString();
                            diag.descripcion = cursorDefuncion["DESCRIPCION"] == null ? "" : cursorDefuncion["DESCRIPCION"].ToString();
                            /*try
                            {
                                diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FECHA"].ToString(); //((DateTime)cursorDiagnosticos["FECHA"]).ToString("yyyy-MM-dd");

                            }
                            catch (Exception)
                            {
                                diag.fecha = cursorDiagnosticos["FECHA"] == null ? "" : cursorDiagnosticos["FECHA"].ToString();


                            }*/

                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.diagnosticosDefuncion.Add(diag);
                        }

                        while (cursorESAS.Read())
                        {
                            EscalaEsas diag = new EscalaEsas();

                            // diag.codigo = cursorESAS["DESCRIPCION"] == null ? "" : cursorESAS["DESCRIPCION"].ToString();
                            diag.descripcion = cursorESAS["DESCRIPCION"] == null ? "" : cursorESAS["DESCRIPCION"].ToString();
                            diag.valor = cursorESAS["valor"] == null ? "" : cursorESAS["valor"].ToString();

                            //MapPropertyToCursorRow<DiagnosticoEncuentro>(diag, cursorDiagnosticos);
                            reg.escalaEsas.Add(diag);
                        }


                        while (cursorHF.Read())
                        {
                            HistorialFamiliarModel hf = new HistorialFamiliarModel();

                            hf.parentesco = cursorHF["PARENTESCO"] == null ? "" : cursorHF["PARENTESCO"].ToString();
                            hf.diagnostico = cursorHF["DIAGNOSTICO"] == null ? "" : cursorHF["DIAGNOSTICO"].ToString();
                            hf.fallecido = cursorHF["FALLECIDO"] == null ? "" : cursorHF["FALLECIDO"].ToString();
                            hf.causa = cursorHF["CAUSA"] == null ? "" : cursorHF["CAUSA"].ToString();
                            // hf.descripcion = cursorHF["DESCRIPCION"] == null ? "" : cursorHF["DESCRIPCION"].ToString();
                            reg.Familiar_historico.Add(hf);
                        }

                        while (cursorAlergias.Read())
                        {
                            AlergiasModel alergia = new AlergiasModel();

                            alergia.tipoalergia = cursorAlergias["tipoalergia"] == null ? "" : cursorAlergias["tipoalergia"].ToString();
                            alergia.alergicoa = cursorAlergias["alergicoa"] == null ? "" : cursorAlergias["alergicoa"].ToString();
                            alergia.fecha = cursorAlergias["fecha"] == null ? "" : cursorAlergias["fecha"].ToString();
                            reg.Alergias_historico.Add(alergia);
                        }

                        return reg;
                    }
                }
            }
            catch (Exception e)
            {

                return null;
            }

        }


        public bool ValidaDiagnosticoAlert(string codDiagnostico)
        {
            bool Pluri = false;

            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {

                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".VALIDA_DIAG_ALERT";

                        com.Parameters.Add("P_COD_DIAG", OracleDbType.Varchar2).Value = codDiagnostico;


                        var output = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();




                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {


                            Pluri = true;
                        }



                        return Pluri;
                    }
                }
            }
            catch (Exception e)
            {

                return false;
            }

        }


        public string ValidaSeguimientoTel(int IdAfiliado)
        {
            string Pluri = null;

            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {

                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".VALIDA_SEG_TEL";

                        com.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = IdAfiliado;


                        var output = com.Parameters.Add("P_RESULT", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();




                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            var fecha = cursor["fecha"].ToString();
                            var auto = cursor["NUM_AUTORIZACION"].ToString();

                            Pluri = "El afiliado ya posee un seguimiento telefónico para la autorización: " + auto + " Fecha: " + fecha;
                        }



                        return Pluri;
                    }
                }
            }
            catch (Exception e)
            {

                return e.Message;
            }

        }


        public List<Pluripatologico> CONSULTA_PLURI_AFI_MES(int IdAfiliado, string mes, string prestador)
        {
            List<Pluripatologico> Pluri = new List<Pluripatologico>();

            try
            {
                using (OracleConnection conn = new OracleConnection(oraConn))
                {

                    conn.Open();
                    using (OracleCommand com = conn.CreateCommand())
                    {
                        com.BindByName = true;
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandText = pkgprogramas + ".CONSULTA_PLURI_AFI_MES";

                        com.Parameters.Add("P_AFILIADO", OracleDbType.Int64).Value = IdAfiliado;
                        com.Parameters.Add("P_FECHA", OracleDbType.Varchar2).Value = Convert.ToInt32(mes);
                        com.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestador;

                        var output = com.Parameters.Add("P_REG_PTLG", OracleDbType.RefCursor);
                        output.Direction = ParameterDirection.Output;



                        com.ExecuteNonQuery();




                        var cursor = ((OracleRefCursor)output.Value).GetDataReader();

                        while (cursor.Read())
                        {
                            Pluripatologico reg = new Pluripatologico();
                            reg.diagnosticos = new List<DiagnosticoEncuentro>();
                            reg.medicamentos_prescritos = new List<MedicamentoPrescritoModel>();
                            reg.Familiar_historico = new List<HistorialFamiliarModel>();
                            reg.Alergias_historico = new List<AlergiasModel>();
                            reg.referimiento = new List<Referimiento>();
                            MapPropertyToCursorRow<Pluripatologico>(reg, cursor, "yyyy-MM-dd");

                            reg.Id = Convert.ToInt32(cursor["ID"].ToString());
                            reg.fechaPotasio = cursor["FECHA_CREACION"].ToString();
                            reg.especialidad = cursor["ESPECIALIDAD"].ToString();
                            reg.tipo_visita = cursor["TIPO_VISITA"].ToString();
                            Pluri.Add(reg);
                        }



                        return Pluri;
                    }
                }
            }
            catch (Exception e)
            {

                return null;
            }

        }




        public void MapPropertyToCursorRow<T>(T obj, OracleDataReader reader, string dataFormat)
        {
            try
            {
                foreach (var prop in obj.GetType().GetProperties())
                {
                    var attrs = prop.GetCustomAttributes(false);

                    if (attrs.OfType<IgnoreField>().Count() == 0)
                    {
                        try
                        {
                            var name = prop.Name.ToUpper();

                            int pos = reader.GetOrdinal(name);
                            object value = reader.GetValue(pos);

                            var cols = reader.GetSchemaTable().Rows.OfType<DataRow>().Select(row => row["ColumnName"]);

                            if (value != null)
                            {

                                if (value.ToString() == "S")
                                    value = true;

                                if (value.ToString() == "N")
                                    value = false;


                                if (attrs.OfType<ParseToDate>().Count() > 0 && value.ToString().Length > 0)
                                {
                                    DateTime date = ((DateTime)value);
                                    prop.SetValue(obj, date.ToString(dataFormat));
                                }
                                else
                                {
                                    value = Convert.ChangeType(value, prop.PropertyType);
                                    prop.SetValue(obj, value);
                                }


                            }


                        }
                        catch (Exception exception)
                        {
                            //  throw exception;
                        }
                    }

                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public OracleParameter MapPropertyOfType<T>(string suffix, OracleParameterCollection commandParameters, System.Reflection.PropertyInfo prop, T reg)
        {
            //List<String> declarations = new List<string>();

            var name = suffix + prop.Name.ToUpper();
            var type = OracleDbType.Varchar2;
            var attrs = prop.GetCustomAttributes(false);

            if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(Int32) || prop.PropertyType == typeof(Int16) || prop.PropertyType == typeof(Int64))
            {
                type = OracleDbType.Decimal;
                //declarations.Add(name + " NUMBER, \n");
                decimal valor = decimal.Round(decimal.Parse((prop.GetValue(reg) ?? 0).ToString()), 2); //miguel willmore
                if (valor == 0)
                {
                    commandParameters.Add(name, type).Value = DBNull.Value;
                }
                else
                {
                    commandParameters.Add(name, type).Value = decimal.Round(decimal.Parse((prop.GetValue(reg) ?? 0).ToString()), 2);
                }
                //fin miguel willmore

            }
            if (prop.PropertyType == typeof(bool))
            {
                type = OracleDbType.Varchar2;
                //declarations.Add(name + " VARCHAR, \n");
                commandParameters.Add(name, type).Value = (bool)prop.GetValue(reg) ? "S" : "N";
            }
            else if (attrs.OfType<ParseToDate>().Count() > 0)
            {
                type = OracleDbType.Date;
                //declarations.Add(name + " DATE, \n");
                var val = prop.GetValue(reg);
                commandParameters.Add(name, type).Value = val != null ? (object)DateTime.Parse(val.ToString()) : DBNull.Value;

                //commandParameters.Add(name, type).Value = val != null ? (object)DateTime.ParseExact(val.ToString(), "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) : DBNull.Value;
            }
            else if (prop.PropertyType == typeof(string))
            {
                type = OracleDbType.Varchar2;
                //declarations.Add(name + " VARCHAR, \n");
                commandParameters.Add(name, type).Value = prop.GetValue(reg) ?? "";
            }

            //var _result = string.Join("", declarations);

            //declarations.Add(name + ", \n");
            return commandParameters[name];
        }


        public static void SendMail(string add, string Subject, string mensaje, string correoUsuario, bool ishtml = false)
        {
            try
            {
                SendMail(add, Subject, mensaje, correoUsuario, ConfigurationManager.AppSettings["EnviarCorreo"], ishtml);
            }
            catch { }
        }
        public static void SendMailLazosContigo(string add, string Subject, string mensaje, string correoUsuario, bool ishtml = false)
        {
            try
            {
                SendMailLazosContigo(add, Subject, mensaje, correoUsuario, ConfigurationManager.AppSettings["EnviarCorreo"], ishtml);
            }
            catch { }
        }
        public static void SendMailLazosContigo(string add, string Subject, string mensaje, string correoUsuario, string EnviarCorreo, bool ishtml = false)
        {

            SmtpClient Smtp_Server = new SmtpClient();
            MailMessage e_mail = new MailMessage();
            try
            {

                Smtp_Server.UseDefaultCredentials = true;

                if (ConfigurationManager.AppSettings["uselogin"].ToString().ToUpper() == "TRUE")
                    Smtp_Server.Credentials = new System.Net.NetworkCredential(ConfigurationManager.AppSettings["useremail"], ConfigurationManager.AppSettings["pwdemail"]);

                Smtp_Server.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);

                Smtp_Server.EnableSsl = false;

                Smtp_Server.Host = ConfigurationManager.AppSettings["host"];// '' "serarsexc02.palic.local"

                e_mail = new MailMessage();

                e_mail.From = new MailAddress(ConfigurationManager.AppSettings["from"]);

                foreach (var address in add.Replace(",", ";").Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    e_mail.To.Add(new MailAddress(address));
                }

                e_mail.Subject = Subject + (correoUsuario == "" ? " - Usuario.:" + correoUsuario : "");

                e_mail.IsBodyHtml = ishtml;

                e_mail.Body = mensaje;

                Smtp_Server.Send(e_mail);
            }
            catch
            {

            }
            finally
            {
                e_mail.Dispose();
                Smtp_Server.Dispose();
            }

        }


        public static void SendMail(string add, string Subject, string mensaje, string correoUsuario, string EnviarCorreo, bool ishtml = false)
        {
            if (EnviarCorreo.ToUpper() == "TRUE")
            {
                SmtpClient Smtp_Server = new SmtpClient();
                MailMessage e_mail = new MailMessage();
                try
                {

                    Smtp_Server.UseDefaultCredentials = true;

                    if (ConfigurationManager.AppSettings["uselogin"].ToString().ToUpper() == "TRUE")
                        Smtp_Server.Credentials = new System.Net.NetworkCredential(ConfigurationManager.AppSettings["useremail"], ConfigurationManager.AppSettings["pwdemail"]);

                    Smtp_Server.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);

                    Smtp_Server.EnableSsl = false;

                    Smtp_Server.Host = ConfigurationManager.AppSettings["host"];// '' "serarsexc02.palic.local"

                    e_mail = new MailMessage();

                    e_mail.From = new MailAddress(ConfigurationManager.AppSettings["from"]);

                    foreach (var address in add.Replace(",", ";").Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        e_mail.To.Add(new MailAddress(address));
                    }

                    e_mail.Subject = Subject + (correoUsuario == "" ? " - Usuario.:" + correoUsuario : "");

                    e_mail.IsBodyHtml = ishtml;

                    e_mail.Body = mensaje;

                    Smtp_Server.Send(e_mail);
                }
                catch
                {

                }
                finally
                {
                    e_mail.Dispose();
                    Smtp_Server.Dispose();
                }
            }
        }


        public int CancelarReceta(string ID, string usuario, string comentario)
        {
            int codigo = 0;
            var conn = new OracleConnection(oraConn);
            OracleTransaction tran = null;
            try
            {
                conn.Open();
                tran = conn.BeginTransaction();
                using (OracleCommand command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = tran;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "WEB_PKG_FARMACIA.CANCELAR_RECETA";

                    command.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int64).Value = ID;
                    command.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = comentario;

                    command.ExecuteNonQuery();

                    tran.Commit();
                    conn.Close();
                }
                return codigo;
            }
            catch (Exception e)
            {
                tran.Rollback();
                conn.Close();
                throw;
            }
            //using (var conn = new OracleConnection(oraConn))
            //{

            //}


        }


        public int ActualizarReceta(Receta instance, string usuario)
        {
            int codigo = 0;
            var conn = new OracleConnection(oraConn);
            OracleTransaction tran = null;
            try
            {
                conn.Open();
                tran = conn.BeginTransaction();
                using (OracleCommand command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = tran;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "WEB_PKG_FARMACIA.BORRAR_RECETA_DETALLE";

                    command.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int64).Value = instance.ID;

                    command.ExecuteNonQuery();

                    codigo = instance.ID;

                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "WEB_PKG_FARMACIA.UPDATE_USU_ACT_REC";
                    command.Parameters.Clear();
                    command.Parameters.Add("P_ID_RECETA", OracleDbType.Int64).Value = instance.ID;
                    command.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("P_ESTATUS", OracleDbType.Int64).Value = instance.Cod_estatus;
                    command.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = instance.comentario;
                    command.Parameters.Add("P_FECHAFIN", OracleDbType.Varchar2).Value = instance.Fecha_Fin;
                    command.ExecuteNonQuery();

                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "WEB_PKG_FARMACIA.BORRAR_LIBERACION_DET";
                    command.Parameters.Clear();
                    command.Parameters.Add("P_NMTRANSACCION", OracleDbType.Int64).Value = codigo;
                    command.ExecuteNonQuery();
                    foreach (RecetaDetalle detalles in instance.Detalle)
                    {
                        if (codigo > 0)
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = "WEB_PKG_FARMACIA.UPDATE_LIBERACION_DET";
                            command.Parameters.Clear();
                            command.Parameters.Add("P_NMTRANSACCION", OracleDbType.Int64).Value = codigo;
                            command.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = detalles.MedicamentoId;
                            command.Parameters.Add("P_DOSIS", OracleDbType.Varchar2).Value = detalles.Dosis;
                            command.Parameters.Add("P_DIAS", OracleDbType.Int64).Value = Convert.ToInt32(detalles.Dia);
                            command.Parameters.Add("P_FRECUENCIA", OracleDbType.Int64).Value = Convert.ToInt32(detalles.Frecuencia);
                            command.Parameters.Add("P_USO_CONTINUO", OracleDbType.Int64).Value = Convert.ToInt32(detalles.UsoContinuo);
                            command.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = detalles.MedicamentoNombre;
                            command.Parameters.Add("P_TIPO", OracleDbType.Varchar2).Value = detalles.Tipo;
                            command.Parameters.Add("P_COD_ESTATUS", OracleDbType.Int64).Value = Convert.ToInt32(instance.Cod_estatus);
                            command.ExecuteNonQuery();

                        }
                    }



                    tran.Commit();
                    conn.Close();
                }
                return codigo;
            }
            catch (Exception e)
            {
                tran.Rollback();
                conn.Close();
                throw;
            }
            //using (var conn = new OracleConnection(oraConn))
            //{

            //}


        }
        #region Doble auth
        public DataTable SELECT_TBL_USER(string username)
        {
            DataTable dt = null;
            try
            {
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand($"select  EMAIL, NOMBRE,IND_DOBLE_AUTH  from dbaper.ws_usuarios_prestadores where UPPER(USUARIO)='{username.ToUpper()}'", con))
                    {
                        cmd.CommandType = CommandType.Text; cmd.BindByName = true;

                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            dt = new DataTable();
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                //if (ex.Errors != null && ex.Errors.Count > 0 && ex.Errors[0].Number == 20431)
                //    mensajeError = Mensaje(ex.Message);
                //else
                //    throw;
            }
            return dt;
        }

        public int GuardarReceta(Receta instance, string usuario)
        {
            int codigo = 0;
            var conn = new OracleConnection(oraConn);
            OracleTransaction tran = null;
            try
            {
                conn.Open();
                tran = conn.BeginTransaction();
                using (OracleCommand command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = tran;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "WEB_PKG_FARMACIA.CREA_LIBERACION_ENC";
                    command.Parameters.Add("P_TIP_REMITENTE", OracleDbType.Varchar2).Value = "NO_MEDICO";
                    command.Parameters.Add("P_REMITENTE", OracleDbType.Int64).Value = instance.REMITENTE;
                    command.Parameters.Add("P_FEC_RECETA", OracleDbType.Date).Value = DateTime.Now;
                    command.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = instance.CDPerson;
                    command.Parameters.Add("P_ASE_USO", OracleDbType.Int64).Value = DBNull.Value;// instance.ASE_USO;
                    command.Parameters.Add("P_NUM_PLA", OracleDbType.Int64).Value = instance.Plastico;
                    command.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                    command.Parameters.Add("P_TELEFONO", OracleDbType.Int64).Value = "0";// instance.Telefono;
                    command.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = instance.comentario;

                    var result = command.Parameters.Add("R_NMTRANSACCION", OracleDbType.Int64);
                    result.Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    codigo = int.Parse(result.Value.ToString());


                    foreach (RecetaDetalle detalles in instance.Detalle)
                    {
                        if (codigo > 0)
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = "WEB_PKG_FARMACIA.CREA_LIBERACION_DET";
                            command.Parameters.Clear();
                            command.Parameters.Add("P_NMTRANSACCION", OracleDbType.Int64).Value = codigo;
                            command.Parameters.Add("P_COBERTURA", OracleDbType.Varchar2).Value = detalles.MedicamentoId;
                            command.Parameters.Add("P_DOSIS", OracleDbType.Int64).Value = detalles.Dosis;
                            command.Parameters.Add("P_DIAS", OracleDbType.Int64).Value = Convert.ToInt32(detalles.Dia);
                            command.Parameters.Add("P_FRECUENCIA", OracleDbType.Int64).Value = Convert.ToInt32(detalles.Frecuencia);
                            command.Parameters.Add("P_USO_CONTINUO", OracleDbType.Int64).Value = Convert.ToInt32(detalles.UsoContinuo);
                            command.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = detalles.MedicamentoNombre;
                            command.Parameters.Add("P_TIPO", OracleDbType.Varchar2).Value = detalles.Tipo;
                            command.ExecuteNonQuery();
                        }
                    }


                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "WEB_PKG_FARMACIA.DISTRIBUCION_USO_CONTINUO_WEB"; //cambio de WEB_PKG_FARMACIA.DISTRIBUCION_USO_CONTINUO a WEB_PKG_FARMACIA.DISTRIBUCION_USO_CONTINUO_WEB
                    command.Parameters.Clear();
                    command.Parameters.Add("P_LIBERACION", OracleDbType.Int64).Value = codigo;
                    command.ExecuteNonQuery();



                    tran.Commit();
                    conn.Close();
                }
                return codigo;
            }
            catch (Exception e)
            {
                tran.Rollback();
                conn.Close();
                throw;
            }
            //using (var conn = new OracleConnection(oraConn))
            //{

            //}


        }
        public void GuardarDobleAuth(UserDobleAuth user)
        {

            try
            {
                using (OracleConnection connection = new OracleConnection(oraConn))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand("DBAPER.WEB_PKG_DOBLE_AUTH.GUARDAR_TBL_USER_DOBLE_AUTH", connection);
                    command.BindByName = true;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("P_USERNAME", OracleDbType.Varchar2).Value = user.userName;
                    command.Parameters.Add("P_EMAIL", OracleDbType.Varchar2).Value = user.email;
                    command.Parameters.Add("P_TOKEN", OracleDbType.Int32).Value = user.token;
                    command.Parameters.Add("P_ORIGEN", OracleDbType.Varchar2).Value = user.origen;
                    command.ExecuteNonQuery();

                }
            }
            catch (Exception e)
            {
                throw e;
            }


        }

        public void ActualizaEsatusDoubleAuth(string id, string estatus)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand("DBAPER.WEB_PKG_DOBLE_AUTH.ACTUALIZA_ESTATUS_TOKEN", con))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                        cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;

                        cmd.Connection.Open();
                        var dr = cmd.ExecuteNonQuery();



                    }

                }
            }
            catch (Exception e)
            {

                throw e;
            }


        }
        public UserDobleAuth ValidarDobleAuth(string username, string token)
        {
            var result = new UserDobleAuth();
            try
            {
                using (OracleConnection con = new OracleConnection(oraConn))
                {
                    using (OracleCommand cmd = new OracleCommand("DBAPER.WEB_PKG_DOBLE_AUTH.VALIDA_TOKEN", con))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("P_USERNAME", OracleDbType.Varchar2).Value = username;
                        cmd.Parameters.Add("P_TOKEN", OracleDbType.Int64).Value = token;
                        cmd.Parameters.Add("objCursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                        cmd.Connection.Open();
                        var dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            result = new UserDobleAuth
                            {
                                id = dr["id"].ToString(),
                                userName = dr["username"].ToString(),
                                token = dr["token"].ToString(),
                                fecha = DateTime.Parse(dr["fecha"].ToString()),
                                fechaExpira = DateTime.Parse(dr["fecha_Expira"].ToString()),
                                email = dr["email"].ToString(),
                                origen = dr["origen"].ToString(),
                                estatus = dr["estatus"].ToString()
                            };
                        }
                        return result;

                    }

                }
            }
            catch (Exception e)
            {

                throw e;
            }




        }

        public async Task SendMailHtmlAsync(string add, string Subject, string htmlBody, bool bcc = false)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new SendGridClient("");
                var from = new EmailAddress("noreply@mapfresaludars.com.do", "MAPFRE SALUD ARS");

                var msg = new SendGridMessage()
                {
                    From = new EmailAddress("noreply@mapfresaludars.com.do", "MAPFRE SALUD ARS"),
                    Subject = Subject,
                    PlainTextContent = "",
                    HtmlContent = htmlBody
                };

                foreach (var address in add.Replace(",", ";").Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    msg.AddTo(MailHelper.StringToEmailAddress(address));
                }


                var response = await client.SendEmailAsync(msg);
            }
            catch (Exception EX)
            {

                throw;
            }


        }

        #endregion
    }
}