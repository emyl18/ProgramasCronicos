using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Web;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Controllers
{
    public class DataManagerActividadesEducativas
    {

        string constr ="";//ConnectionActividadesEducativas
        string pkg = "WEB_PKG_ACTIVIDADESEDUCATIVAS";
        public DataManagerActividadesEducativas()
        { ARSPalicDll.ARSPalicDll dll = new ARSPalicDll.ARSPalicDll();
            constr = dll.Decrypt(ConfigurationManager.AppSettings["Connection"]);
        }
        #region Charlas        
        public List<Charlas> SELECT_PROGRAMAS_PREVENTIVOS_C(int id = 0)
        {
            List<Charlas> r = new List<Models.Charlas>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PROGRAMAS_PREVENTIVOS_C", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        r.Add(new Charlas()
                        {
                            Id = Convert.ToInt32(dr["ID"]),
                            Descripcion = dr["DESCRIPCION"].ToString(),
                            Estatus = dr["Estatus"].ToString(),
                            Fecha_Creacion = Convert.ToDateTime(dr["Fecha_creacion"]),
                            ProgramaId = Convert.ToInt32(dr["ProgramaId"]),
                            DescripcionPrograma = dr["NOMBRE"].ToString(),
                            Fecha_Modificacion = Convert.ToDateTime(dr["Fecha_Modificacion"]),
                            TipoCoberturaId = dr["TIPO_COBERTURA"].ToString(),
                            CoberturaId = (dr["COBERTURA"] == DBNull.Value) ? 0 : Convert.ToInt32(dr["COBERTURA"])
                        });
                    }
                }
            }
            return r;
        }

        public DataTable SELECT_PROGRAMAS_PREVENTIVOS()
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PROGRAMAS_PREVENTIVOS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    new OracleDataAdapter(cmd).Fill(r);
                }
            }
            return r;
        }

        public DataTable SELECT_TBL_ESQUEMA40_SELECT(string p_SubGrupo, string p_tip_cob, int rep = 1)
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand("dbasol.WEB_PKG_EVENTOSPYP.TBL_ESQUEMA40_SELECT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_SubGrupo", OracleDbType.Varchar2).Value = p_SubGrupo;
                    cmd.Parameters.Add("p_tip_cob", OracleDbType.Int64).Value = p_tip_cob;
                    cmd.Parameters.Add("p_Rep", OracleDbType.Int64).Value = rep;
                    cmd.Parameters.Add("objCursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    new OracleDataAdapter(cmd).Fill(r);
                }
            }
            return r;
        }

        public DataTable PROGRAMAS_PREVENTIVOS_CHARLAS(int PROGRAMAID)
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".PROGRAMAS_PREVENTIVOS_CHARLAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_PROGRAMAID", OracleDbType.Int64).Value = PROGRAMAID;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    new OracleDataAdapter(cmd).Fill(r);
                }
            }
            return r;
        }

        public DataTable SELECT_PROGRAMAS_PREVENTIVOS2()
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PROGRAMAS_PREVENTIVOS2", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    new OracleDataAdapter(cmd).Fill(r);
                }
            }
            return r;
        }

        public int INSERT_PROGRAMAS_PREVENTIVOS_C(Charlas param)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".INSERT_PROGRAMAS_PREVENTIVOS_C", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = param.Id;
                    cmd.Parameters.Add("P_PROGRAMAID", OracleDbType.Int64).Value = param.ProgramaId;
                    cmd.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = param.Descripcion;
                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = param.Estatus;
                    cmd.Parameters.Add("P_TIPOCOBERTURA", OracleDbType.Varchar2).Value = "";
                    cmd.Parameters.Add("P_COBERTURA", OracleDbType.Int64).Value = 0;
                    cmd.Parameters.Add("P_IDR", OracleDbType.Int64).Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    r = Convert.ToInt32(cmd.Parameters["P_IDR"].Value.ToString());
                }
            }
            return r;
        }

        public int DELETE_PROGRAMAS_PREVENTIVOS_C(int id)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".DELETE_PROGRAMAS_PREVENTIVOS_C", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;
                    cmd.ExecuteNonQuery();

                }
            }
            return r;
        }

        #endregion

        #region Prestadores

        public DataTable SELECT_PRESTADORES()
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PRESTADORES", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    new OracleDataAdapter(cmd).Fill(r);
                }
            }
            return r;
        }
        public DataTable SELECT_PRESTADORES2()
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PRESTADORES2", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    new OracleDataAdapter(cmd).Fill(r);
                }
            }
            return r;
        }

        public List<Prestadores> SELECT_PRESTADORES_ACT_EDU(int id = 0)
        {
            List<Prestadores> r = new List<Models.Prestadores>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PRESTADORES_ACT_EDU", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        r.Add(new Prestadores()
                        {
                            Id = Convert.ToInt32(dr["ID"]),
                            CodigoPrestador = Convert.ToInt32(dr["CODIGO_PRESTADOR"]),
                            TipoPrestador = dr["TIPO_PRESTADOR"].ToString(),
                            Estatus = dr["ESTATUS"].ToString(),
                            Monto = Convert.ToDecimal(dr["MONTO"]),
                            Prestador = dr["NOMBRE"].ToString(),
                            CantidadMinima = Convert.ToInt32(dr["CantidadMinimaParticipante"]),
                            MontoParticipante = Convert.ToDecimal(dr["MONTOPARTICIPANTE"]),
                            Correos = dr["CORREOS"].ToString()
                        });
                    }
                }
            }
            return r;
        }

        public DataTable SELECT_ACTIVIDADES_EDUCATIVAS(DateTime FechaDesde, DateTime FechaHaAsta, int p_prestador)
        {
            DataTable dt = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_ACTIVIDADES_EDUCATIVAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("P_FECHADESDE", OracleDbType.Date).Value = FechaDesde;
                    cmd.Parameters.Add("P_FECHAHASTA", OracleDbType.Date).Value = FechaHaAsta;
                    cmd.Parameters.Add("P_PRESTADORID", OracleDbType.Int64).Value = p_prestador;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public List<Actividades> SELECT_ACTIVIDADES_EDUCATIVAS(int id, int p_prestador)
        {
            List<Actividades> r = new List<Models.Actividades>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_ACTIVIDADES_EDUCATIVAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;
                    cmd.Parameters.Add("p_prestador", OracleDbType.Int64).Value = p_prestador;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        string[] horario = dr["horario"].ToString().Split(':');

                        string[] ampm = horario[1].Split(' ');
                        r.Add(new Actividades()
                        {

                            Id = Convert.ToInt32(dr["ID"]),
                            Charla = dr["DESCRIPCION"].ToString(),
                            CharlaId = Convert.ToInt32(dr["CHARLAID"]),
                            Estatus = dr["ESTATUS"].ToString(),
                            FechaActividad = Convert.ToDateTime(dr["FECHAACTIVIDAD"]),
                            FechaCreacion = Convert.ToDateTime(dr["FECHACREACION"]),
                            Prestador = dr["NOM_COM"].ToString(),
                            PrestadorId = Convert.ToInt32(dr["PRESTADORID"]),
                            Programa = dr["NOMBRE"].ToString(),
                            ProgramaId = Convert.ToInt32(dr["PROGRAMAID"]),
                            Tema = dr["TEMA"].ToString(),
                            Cantidad = Convert.ToInt32(dr["cantidad"]),
                            Costo = Convert.ToDecimal(dr["COSTO"]),
                            Radicacion = dr["RADICACION"].ToString(),
                            Correos = dr["correos"].ToString(),
                            modalidadvalor = dr["modalidad"].ToString(),
                            facilitador = dr["facilitador"].ToString(),
                            horavalor = horario[0],
                            minutosvalor = ampm[0],
                            horariovalor = ampm[1],
                            descHorario = dr["horario"].ToString(),
                            usuarioActualiza= dr["USUARIOUPDATE"].ToString(),
                            usuario= dr["USUARIOCREA"].ToString()

                        });


                    }
                }
            }
            return r;
        }
        public object Validaparametro(object valor)
        {

            if (valor == null)
            {
                return DBNull.Value;
            }
            else
                return valor.ToString();
        }
        public void VALIDA_AFILIADOS(Participantes participante, int eventoid, int prestadorid)
        {
            // List<Actividades> r = new List<Models.Actividades>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".VALIDA_AFILIADOS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_PRESTADORES", OracleDbType.Int64).Value = prestadorid;
                    cmd.Parameters.Add("P_IDENTIFICACION", OracleDbType.Varchar2).Value = participante.Identificacion.Replace("'","");
                    cmd.Parameters.Add("P_EVENTOID", OracleDbType.Int64).Value = eventoid;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    participante.Estatus = "NO SE ENCUENTRA";
                    while (dr.Read())
                    {
                        participante.Cdperson = dr["CDPERSON"].ToString();
                        participante.Afiliado = dr["AFILIADO"].ToString();
                        participante.Estatus = dr["TIPOPLAN"].ToString();
                        participante.participacion = Convert.ToInt32 ( dr["participacion"].ToString());
                    }
                }
            }
            //return r;
        }

        public int INSERT_PRESTADORES_ACT_EDU(Prestadores param)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".INSERT_PRESTADORES_ACT_EDU", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = param.Id;
                    cmd.Parameters.Add("V_CODIGO_PRESTADOR", OracleDbType.Int64).Value = param.CodigoPrestador;
                    cmd.Parameters.Add("V_TIPO_PRESTADOR", OracleDbType.Varchar2).Value = "NO_MEDICO";
                    cmd.Parameters.Add("V_ESTATUS", OracleDbType.Varchar2).Value = param.Estatus;
                    cmd.Parameters.Add("V_MONTO", OracleDbType.Int64).Value = param.Monto;
                    cmd.Parameters.Add("v_CantidadMinimaParticipante", OracleDbType.Int64).Value = param.CantidadMinima;
                    cmd.Parameters.Add("V_MONTOPARTICIPANTE", OracleDbType.Int64).Value = param.MontoParticipante;
                    cmd.Parameters.Add("V_CORREOS", OracleDbType.Varchar2).Value = param.Correos;
                    cmd.Parameters.Add("V_IDR", OracleDbType.Int64).Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    r = Convert.ToInt32(cmd.Parameters["V_IDR"].Value.ToString());
                }
            }
            return r;
        }

        public int INSERT_PARTICIPANTES(Participantes param, out int duplicado)
        {
            int r = 0;
            duplicado = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".INSERT_PARTICIPANTES", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_EVENTOID", OracleDbType.Int64).Value = param.EventoId;
                    cmd.Parameters.Add("V_CDPERSON", OracleDbType.Int64).Value = param.Cdperson;
                    cmd.Parameters.Add("V_TELEFONO", OracleDbType.Varchar2).Value = param.Telefono.Trim().Replace(" ", "");
                    cmd.Parameters.Add("V_CORREO", OracleDbType.Varchar2).Value = (param.Correo == null ? "" : param.Correo);
                    cmd.Parameters.Add("V_USERCREA", OracleDbType.Varchar2).Value = param.UserName;
                    cmd.Parameters.Add("V_TIPOPLAN", OracleDbType.Varchar2).Value = param.Estatus;
                    cmd.Parameters.Add("V_REGISTRADO", OracleDbType.Int64).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("V_DUPLICADO", OracleDbType.Int64).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = param.Id;
                    cmd.Parameters.Add("V_IDENTIFICACION", OracleDbType.Varchar2).Value = param.Identificacion;

                    cmd.ExecuteNonQuery();
                    r = Convert.ToInt32(cmd.Parameters["V_REGISTRADO"].Value.ToString());
                    duplicado = Convert.ToInt32(cmd.Parameters["V_DUPLICADO"].Value.ToString());
                }
            }
            return r;
        }

        public int UPDATE_PARTICIPANTES(string CDPERDON, int ID)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".UPDATE_PARTICIPANTES", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_CDPERSON", OracleDbType.Int64).Value = CDPERDON;
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = ID;

                    r = cmd.ExecuteNonQuery();
                }
            }
            return r;
        }
        public int UPDATE_PARTICIPANTE(int ID, string correo, string telefono)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".UPDATE_PARTICIPANTE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_TELEFONO", OracleDbType.Varchar2).Value = telefono;
                    cmd.Parameters.Add("V_CORREO", OracleDbType.Varchar2).Value = correo;
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = ID;

                    r = cmd.ExecuteNonQuery();
                }
            }
            return r;
        }

        public int BORRAR_PARTICIPANTE(int ID)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BORRAR_PARTICIPANTE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = ID;

                    r = cmd.ExecuteNonQuery();
                }
            }
            return r;
        }
        public Participantes SELECT_PARTICIPANTE(int ID)
        {
            Participantes par = null;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PARTICIPANTE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = ID;
             
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        par =new Participantes()
                        {
                            Identificacion = "'" + dr["IDENTIFICACION"].ToString(),
                            Afiliado = dr["AFILIADO"].ToString(),
                            Correo = dr["CORREO"].ToString(),
                        
                            Telefono = dr["telefono"].ToString(),
                          
                            Id = Convert.ToInt32(dr["Id"])                           
                        };
                    }
                }
            }
            return par;
        }


        public List<Participantes> SELECT_PARTICIPANTES(int eventoId, int prestador)
        {
            List<Participantes> par = new List<Participantes>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".SELECT_PARTICIPANTES", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_EVENTOID", OracleDbType.Int64).Value = eventoId;
                    cmd.Parameters.Add("V_CODIGO_PRESTADOR", OracleDbType.Int64).Value = prestador;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        par.Add(new Participantes()
                        {
                            Identificacion = "'" + dr["IDENTIFICACION"].ToString(),
                            Afiliado = dr["AFILIADO"].ToString(),
                            Correo = dr["CORREO"].ToString(),
                            Diagnostico = dr["DIAGNOSTICO"].ToString(),
                            NumeroAutorizacion = dr["NUMEROAUTORIZACION"].ToString(),
                            Telefono = dr["telefono"].ToString(),
                            Estatus = dr["estatus"].ToString(),
                            Id = Convert.ToInt32(dr["Id"]),
                            Programa = dr["programa"].ToString(),
                            Servicio = dr["servicio"].ToString(),
                            TipoCobertura = dr["tipo_cobertura"].ToString(),
                            Cobertura = dr["cobertura"].ToString(),
                            Cdperson = dr["CDPERSON"].ToString(),
                            montoAutorizacion = dr["valor"].ToString(),

                        });
                    }
                }
            }
            return par;
        }

        //public List<Afiliadosfarmacard> SelectAfiliadosfarmacard(int plastico)
        //{
        //    List<Afiliadosfarmacard> par = new List<Afiliadosfarmacard>();
        //    using (OracleConnection con = new OracleConnection(constr))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("SELECT DISTINCT O.* FROM DBAPER.AFILIADOS_FARMACARD_OFFLINE O WHERE O.COD_PERSONA IN (" + plastico + ")", con))
        //        {
        //            cmd.CommandType = CommandType.Text;
        //            cmd.Connection.Open();
        //            var dr = cmd.ExecuteReader();

        //            while (dr.Read())
        //            {
        //                par.Add(new Afiliadosfarmacard()
        //                {
        //                    COD_AFILIADO = dr["COD_AFILIADO"].ToString(),
        //                    COD_PERSONA = dr["COD_PERSONA"].ToString(),
        //                    FECHA_INGRESO_AFI = Convert.ToDateTime(dr["FECHA_INGRESO_AFI"]).ToString("dd/MM/yyyy"),
        //                    FECHA_VIGENCIA_AFI = dr["FECHA_VIGENCIA_AFI"].ToString(),
        //                    NOMBRES = dr["NOMBRES"].ToString(),
        //                    APELLIDOS = dr["APELLIDOS"].ToString(),
        //                    CEDULA = dr["CEDULA"].ToString(),
        //                    NSS = dr["NSS"].ToString(),
        //                    CARNET = dr["CARNET"].ToString(),
        //                    IDENTIFICACION_1 = dr["IDENTIFICACION_1"].ToString(),
        //                    PASAPORTE = dr["PASAPORTE"].ToString(),
        //                    GENERO = dr["GENERO"].ToString(),
        //                    FECHA_NACIMIENTO = Convert.ToDateTime(dr["FECHA_NACIMIENTO"]).ToString("dd/MM/yyyy"),
        //                    COD_PARENTESCO = dr["COD_PARENTESCO"].ToString(),
        //                    COD_FAMILIA = dr["COD_FAMILIA"].ToString(),
        //                    TITULAR = dr["TITULAR"].ToString(),
        //                    ESTUDIANTE = dr["ESTUDIANTE"].ToString(),
        //                    COD_CLIENTE = dr["COD_CLIENTE"].ToString(),
        //                    COPAGO_ACUMULADO = dr["COPAGO_ACUMULADO"].ToString(),
        //                    COBERTURA_ACUMULADA = Convert.ToDouble(dr["COBERTURA_ACUMULADA"]),
        //                    DEDUCIBLE_ACUMULADO = dr["DEDUCIBLE_ACUMULADO"].ToString(),
        //                    ESTATUS_SUSPENSION = dr["ESTATUS_SUSPENSION"].ToString(),
        //                    BLCE_GMM = dr["BLCE_GMM"].ToString(),
        //                    COD_POLIZA = dr["COD_POLIZA"].ToString(),
        //                    TIPO_POLIZA = dr["TIPO_POLIZA"].ToString(),
        //                    FECHA_INGRESO_POL = dr["FECHA_INGRESO_POL"].ToString(),
        //                    FECHA_VIGENCIA_POL = dr["FECHA_VIGENCIA_POL"].ToString(),
        //                    TERMINO_ANOS = dr["TERMINO_ANOS"].ToString(),
        //                    RENOVACION_ANTERIOR = dr["RENOVACION_ANTERIOR"].ToString(),
        //                    RENOVACION_SIGUIENTE = dr["RENOVACION_SIGUIENTE"].ToString(),
        //                    RENOVACION_AFILIADO = dr["RENOVACION_AFILIADO"].ToString(),
        //                    COPAGO = dr["COPAGO"].ToString(),
        //                    MONTO_COBERTURA = Convert.ToDouble(dr["MONTO_COBERTURA"]),
        //                    DEDUCIBLE = dr["DEDUCIBLE"].ToString(),
        //                    TOPE_GMM = dr["TOPE_GMM"].ToString(),
        //                    CLIENTE_PRE = dr["CLIENTE_PRE"].ToString(),
        //                    GMM = dr["GMM"].ToString(),
        //                    PRESTIGE = dr["PRESTIGE"].ToString()
        //                });
        //            }
        //        }
        //    }
        //    return par;
        //}

        //public List<Afiliadosfarmacard> SelectAfiliadosfarmacard2(string dato)
        //{
        //    List<Afiliadosfarmacard> par = new List<Afiliadosfarmacard>();
        //    using (OracleConnection con = new OracleConnection(constr))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("SELECT DISTINCT O.COD_PERSONA,O.NOMBRES,O.CEDULA,O.FECHA_NACIMIENTO FROM DBAPER.AFILIADOS_FARMACARD_OFFLINE O WHERE O.DATO_BUSQUEDA LIKE REPLACE ('%" + dato + "%', ' ','%') ORDER BY O.NOMBRES", con))
        //        {
        //            cmd.CommandType = CommandType.Text;
        //            cmd.Connection.Open();
        //            var dr = cmd.ExecuteReader();

        //            while (dr.Read())
        //            {
        //                par.Add(new Afiliadosfarmacard()
        //                {

        //                    COD_PERSONA = dr["COD_PERSONA"].ToString(),
        //                    NOMBRES = dr["NOMBRES"].ToString(),
        //                    CEDULA = dr["CEDULA"].ToString(),
        //                    FECHA_NACIMIENTO = Convert.ToDateTime(dr["FECHA_NACIMIENTO"]).ToString("dd/MM/yyyy")

        //                });
        //            }
        //        }
        //    }
        //    return par;
        //}

        public int DELETE_PRESTADORES_ACT_EDU(int id)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".DELETE_PRESTADORES_ACT_EDU", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = id;
                    cmd.ExecuteNonQuery();

                }
            }
            return r;
        }
        #endregion

        #region Actividades
        public int INSERT_ACTIVIDADES_EDUCATIVAS(Actividades param, int userid,string username)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".INSERT_ACTIVIDADES_EDUCATIVAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = param.Id;
                    cmd.Parameters.Add("V_FECHAACTIVIDAD", OracleDbType.Date).Value = param.FechaActividad;
                    cmd.Parameters.Add("V_PRESTADORID", OracleDbType.Int64).Value = param.PrestadorId;
                    cmd.Parameters.Add("V_PROGRAMAID", OracleDbType.Int64).Value = param.ProgramaId;
                    cmd.Parameters.Add("V_CHARLAID", OracleDbType.Int64).Value = param.CharlaId;
                    cmd.Parameters.Add("V_TEMA", OracleDbType.Varchar2).Value = param.Tema.Trim();
                    cmd.Parameters.Add("V_ESTATUS", OracleDbType.Varchar2).Value = param.Estatus;
                    cmd.Parameters.Add("V_USERIDCREA", OracleDbType.Int64).Value = userid;
                    cmd.Parameters.Add("V_FACILITADOR", OracleDbType.Varchar2).Value = param.facilitador;
                    cmd.Parameters.Add("V_MODALIDAD", OracleDbType.Varchar2).Value = param.modalidadvalor;
                    cmd.Parameters.Add("V_HORARIO", OracleDbType.Varchar2).Value = param.horavalor + ":" + param.minutosvalor + " " + param.horariovalor;
                    cmd.Parameters.Add("V_USUARIO", OracleDbType.Varchar2).Value = username; 
                    cmd.Parameters.Add("V_IDR", OracleDbType.Int64).Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    r = Convert.ToInt32(cmd.Parameters["V_IDR"].Value.ToString());
                }
            }
            return r;
        }

        public int UPDATE_ACTIVIDADES_EDUCATIVAS(int id, string estatus,string usuario)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".UPDATE_ACTIVIDADES_EDUCATIVAS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;
                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                    cmd.ExecuteNonQuery();
                    r = 1;
                }
            }
            return r;
        }

        public bool UPDATE_ESTATUS_PARTICIPANTES(int id, int eventoid, string estatus)
        {
            bool r = false;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".UPDATE_ESTATUS_PARTICIPANTES", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    if (id == 0)
                        cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = DBNull.Value;
                    else
                        cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;

                    cmd.Parameters.Add("P_EVENTOID", OracleDbType.Int64).Value = eventoid;
                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();
                    r = true;
                }
            }
            return r;
        }
        #endregion

        public void CREAR_AUTORIZACION_AE(int ActividadId)
        {
            DataTable r = new DataTable();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand("dbaper.CREAR_AUTORIZACION_AE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ACTIVIDAD", OracleDbType.Int64).Value = ActividadId;
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void sendmailhtml(string add, string Subject, string htmlBody)
        {
            SmtpClient Smtp_Server = new SmtpClient();
            MailMessage m = new MailMessage();

            string Host = ConfigurationManager.AppSettings["Host"];
            int Port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
            string From = ConfigurationManager.AppSettings["From"];

            try
            {
                AlternateView avHtml = AlternateView.CreateAlternateViewFromString(htmlBody, null, MediaTypeNames.Text.Html);
                m.AlternateViews.Add(avHtml);
                m.From = new MailAddress(From);

                foreach (var address in add.Replace(",", ";").Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    m.To.Add(new MailAddress(address));
                }

                m.Subject = Subject;

                Smtp_Server.UseDefaultCredentials = true;
                Smtp_Server.Port = Port;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Host = Host;
                Smtp_Server.Send(m);
            }
            catch (Exception ex)
            {
                //  mensajeError = ex.Message;
            }
            finally
            {
                m.Dispose();
                Smtp_Server.Dispose();
            }
        }

    }
}