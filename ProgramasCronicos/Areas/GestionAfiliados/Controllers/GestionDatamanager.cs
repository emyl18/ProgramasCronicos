using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using Oracle.ManagedDataAccess.Client;
using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Areas.GestionAfiliados.Models;


namespace ProgramasCronicos.Areas.GestionAfiliados.Controllers
{
    public class GestionDatamanager
    {
        string constr = "";//ConnectionActividadesEducativas
        string pkg = "DBAPER.WEB_PKG_CANDIDATO_PROGRAMA";
        public GestionDatamanager()
        {
            ARSPalicDll.ARSPalicDll dll = new ARSPalicDll.ARSPalicDll();
            constr = dll.Decrypt(ConfigurationManager.AppSettings["Connection"]);
        }

        public List<CandidatoPrograma> BUSCAR_CANDIDATOSbyPRESTADOR(string p_prestador)
        {
            List<CandidatoPrograma> r = new List<CandidatoPrograma>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_CANDIDATOSbyPRESTADOR", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = p_prestador;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        var result = new CandidatoPrograma()
                        {

                            id = Convert.ToInt32(dr["ID"]),
                            descripcion = dr["descripcion"].ToString(),
                            prestador = dr["prestador"].ToString(),
                            fecha = dr["fecha"].ToString(),
                            estatus = dr["estatus"].ToString(),
                            usuario_actualiza = dr["usuario_update"].ToString(),
                            fecha_actualiza = dr["fecha_update"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            cantidad = Convert.ToInt32(dr["cantidad"]),
                            cantidad_acepto = Convert.ToInt32(dr["cantidad_acepto"]),
                            porciento = (Convert.ToDouble(dr["cantidad_acepto"]) * 100) / Convert.ToInt32(dr["cantidad"])


                        };
                        if (Convert.ToInt32(dr["cantidad"]) == 0)
                        {
                            result.porciento = 0;
                        }
                        else
                        {
                            result.porciento = Math.Round(result.porciento,2);
                        }
                        r.Add(result);



                    }
                }
            }
            return r;
        }

        public List<CandidatoDetalle> BUSCAR_DETALLE_CANDIDATOSbyIDGestion(string p_idgestion, string prestadoID)
        {
            List<CandidatoDetalle> r = new List<CandidatoDetalle>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_CANDIDATO_DETALLE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ID_CANDIDATO_PROGRAMA", OracleDbType.Int64).Value = p_idgestion;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestadoID;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {

                        r.Add(new CandidatoDetalle()
                        {

                            id = Convert.ToInt32(dr["ID"]),
                            id_candidato_programa = Convert.ToInt32(dr["id_candidato_programa"].ToString()),
                            cdperson = dr["cdperson"].ToString(),
                            identificacion = dr["identificacion"].ToString(),
                            telefono = dr["telefono"].ToString(),
                            diagnostico = dr["diagnostico"].ToString(),
                            fecha = dr["fecha"].ToString(),
                            fecha_actualiza = dr["fecha_update"].ToString(),
                            comentario = dr["comentario"].ToString(),
                            estatus = dr["estatus"].ToString(),
                            usuario_actualiza = dr["usuario_update"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            afiliado = dr["afiliado"].ToString(),




                        });


                    }
                }
            }
            return r;
        }

        public int ACTUALIZAR_ESTATUS(string estatus, string usuario, string id_gestion)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".ACTUALIZA_ESTATUS", con))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID_CANDIDATO_PROGRAMA", OracleDbType.Int64).Value = id_gestion;
                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                    cmd.ExecuteNonQuery();
                    r = 1;
                }
            }
            return r;
        }
        public int GESTIONAR(string estatus, string usuario, string id, string comentario, string id_gestion, string cdperson)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".ACTUALIZA_ESTATUS_D", con))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = id;
                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = estatus;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = usuario;
                    cmd.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = comentario;
                    cmd.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = cdperson;
                    cmd.Parameters.Add("P_ID_CANDIDATO_PROGRAMA", OracleDbType.Int64).Value = id_gestion;
                    cmd.ExecuteNonQuery();
                    r = 1;
                }
            }
            return r;
        }

        public void VALIDA_AFILIADOS(CandidatoDetalle participante, int eventoid, int prestadorid)
        {
            // List<Actividades> r = new List<Models.Actividades>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".VALIDA_AFILIADOS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_PRESTADORES", OracleDbType.Int64).Value = prestadorid;
                    cmd.Parameters.Add("P_IDENTIFICACION", OracleDbType.Varchar2).Value = participante.identificacion.Replace("'", "");
                    cmd.Parameters.Add("P_EVENTOID", OracleDbType.Int64).Value = eventoid;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    participante.estatus = "NO SE ENCUENTRA";
                    while (dr.Read())
                    {
                        participante.cdperson = dr["CDPERSON"].ToString();
                        participante.afiliado = dr["AFILIADO"].ToString();
                        participante.estatus = dr["TIPOPLAN"].ToString();
                    }
                }
            }
            //return r;
        }


        public CandidatoPrograma BUSCAR_CANDIDATOSbyID(string p_id, string prestadorid)
        {
            CandidatoPrograma r = new CandidatoPrograma();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_CANDIDATO_PROGRAMAbyID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_id", OracleDbType.Int64).Value = p_id;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestadorid;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {

                        r = new CandidatoPrograma()
                        {

                            id = Convert.ToInt32(dr["ID"]),
                            descripcion = dr["descripcion"].ToString(),
                            prestador = dr["prestador"].ToString(),
                            fecha = dr["fecha"].ToString(),
                            usuario_actualiza = dr["usuario_update"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            estatus = dr["estatus"].ToString(),


                        };


                    }
                }
            }
            return r;
        }



        public CandidatoPrograma BUSCAR_CANDIDATOS_AFILIADOS(string p_id, string prestadorid)
        {
            CandidatoPrograma r = new CandidatoPrograma();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_CANDIDATO_PROGRAMAbyID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_id", OracleDbType.Int64).Value = p_id;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestadorid;
                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Connection.Open();
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {

                        r = new CandidatoPrograma()
                        {

                            id = Convert.ToInt32(dr["ID"]),
                            descripcion = dr["descripcion"].ToString(),
                            prestador = dr["prestador"].ToString(),
                            fecha = dr["fecha"].ToString(),
                            usuario_actualiza = dr["usuario_update"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            estatus = dr["estatus"].ToString(),


                        };


                    }
                }
            }
            return r;
        }

        public int Guardar_gestion_candidato(CandidatoPrograma param)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".GUARDAR_CANDIDATO_PROGRAMA", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;

                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = param.id;
                    cmd.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = param.descripcion;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = param.prestador;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = param.usuario;


                    //cmd.Parameters["P_ID"].Direction = ParameterDirection.InputOutput; 
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                    r = Convert.ToInt32(cmd.Parameters["P_ID"].Value.ToString());
                }
            }
            return r;
        }

        public int INSERT_Afiliados(CandidatoDetalle param, out int duplicado)
        {
            int r = 0;
            duplicado = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".GUARDAR_CANDIDATO_PROGRAMA_D", con))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = param.id;
                    cmd.Parameters.Add("P_CDPERSON", OracleDbType.Int64).Value = param.cdperson;
                    cmd.Parameters.Add("P_TELEFONO", OracleDbType.Varchar2).Value = param.telefono;
                    cmd.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = param.comentario;
                    cmd.Parameters.Add("P_USUARIO", OracleDbType.Varchar2).Value = param.usuario;
                    cmd.Parameters.Add("P_ID_CANDIDATO_PROGRAMA", OracleDbType.Int64).Value = param.id_candidato_programa;
                    cmd.Parameters.Add("V_REGISTRADO", OracleDbType.Int64).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("V_DUPLICADO", OracleDbType.Int64).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_ESTATUS", OracleDbType.Varchar2).Value = param.estatus;
                    cmd.Parameters.Add("P_DIAGNOSTICO", OracleDbType.Varchar2).Value = param.diagnostico;
                    cmd.Parameters.Add("P_IDENTIFICACION", OracleDbType.Varchar2).Value = param.identificacion.Replace("'", "");

                    cmd.ExecuteNonQuery();
                    r = Convert.ToInt32(cmd.Parameters["V_REGISTRADO"].Value.ToString());
                    duplicado = Convert.ToInt32(cmd.Parameters["V_DUPLICADO"].Value.ToString());
                }
            }
            return r;
        }

        public CandidatoDetalle SELECT_Afiliado(int ID, string prestadorid)
        {
            CandidatoDetalle par = null;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_CANDIDATO_DETALLEbyID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID", OracleDbType.Int64).Value = ID;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestadorid;

                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        par = new CandidatoDetalle()
                        {
                            identificacion = "'" + dr["IDENTIFICACION"].ToString(),
                            afiliado = dr["AFILIADO"].ToString(),
                            id_candidato_programa = Convert.ToInt32(dr["id_candidato_programa"].ToString()),
                            cdperson = dr["cdperson"].ToString(),
                            diagnostico = dr["diagnostico"].ToString(),
                            fecha = dr["diagnostico"].ToString(),
                            fecha_actualiza = dr["fecha_update"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            usuario_actualiza = dr["usuario_update"].ToString(),
                            comentario = dr["comentario"].ToString(),
                            estatus = dr["estatus"].ToString(),
                            telefono = dr["telefono"].ToString(),

                            id = Convert.ToInt32(dr["id"])
                        };
                    }
                }
            }
            return par;
        }


        public List<CandidatoDetalle> SELECT_Afiliados(int P_ID_CANDIDATO_PROGRAMA, string prestadorid)
        {
            List<CandidatoDetalle> par = new List<CandidatoDetalle>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_CANDIDATO_DETALLE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID_CANDIDATO_PROGRAMA", OracleDbType.Int64).Value = P_ID_CANDIDATO_PROGRAMA;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = prestadorid;

                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        par.Add(new CandidatoDetalle()
                        {
                            identificacion = "'" + dr["IDENTIFICACION"].ToString(),
                            afiliado = dr["AFILIADO"].ToString(),
                            id_candidato_programa = Convert.ToInt32(dr["id_candidato_programa"].ToString()),
                            cdperson = dr["cdperson"].ToString(),
                            diagnostico = dr["diagnostico"].ToString(),
                            fecha = dr["fecha"].ToString(),
                            fecha_actualiza = dr["fecha_update"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            usuario_actualiza = dr["usuario_update"].ToString(),
                            comentario = dr["comentario"].ToString(),
                            estatus = dr["estatus"].ToString(),
                            telefono = dr["telefono"].ToString(),

                            id = Convert.ToInt32(dr["id"])
                        });
                    }
                }
            }
            return par;
        }


        public List<Historico> Select_Historico(int P_ID_CANDIDATO_PROGRAMA, string cdperson)
        {
            List<Historico> par = new List<Historico>();
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BUSCAR_HISTORICO", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("P_ID_CANDIDATO_PROGRAMA", OracleDbType.Int64).Value = P_ID_CANDIDATO_PROGRAMA;
                    cmd.Parameters.Add("P_PRESTADOR", OracleDbType.Int64).Value = cdperson;

                    cmd.Parameters.Add("OBJCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        par.Add(new Historico()
                        {
                            prestador = dr["prestador"].ToString(),
                            afiliado = dr["AFILIADO"].ToString(),
                            id_candidato_programa = dr["id_candidato_programa"].ToString(),
                            cdperson = dr["cdperson"].ToString(),
                            fecha = dr["fecha"].ToString(),
                            usuario = dr["usuario"].ToString(),
                            comentario = dr["comentario"].ToString(),
                            estatus = dr["estatus"].ToString(),
                            telefono = dr["telefono"].ToString(),
                            id = Convert.ToInt32(dr["id"])
                        });
                    }
                }
            }
            return par;
        }

        public int BORRAR_CANDIDATO_D(int ID)
        {
            int r = 0;
            using (OracleConnection con = new OracleConnection(constr))
            {
                using (OracleCommand cmd = new OracleCommand(pkg + ".BORRAR_CANDIDATO_D", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.Add("V_ID", OracleDbType.Int64).Value = ID;

                    r = cmd.ExecuteNonQuery();
                }
            }
            return r;
        }
    }
}