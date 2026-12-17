using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ProgramasCronicos.Models.CustomAttributes;

namespace ProgramasCronicos.Models.RegistroEncuentro
{
    public class TipoRegEncuentro
    {
        public static readonly string DiabetesMellitus = "Diabetes_Mellitus";
        public static readonly string HipertensionArterial = "Hipertension_Arterial";
        public static readonly string EnfermedadRenal = "Enfermedad_Renal";
        public static readonly string HipertensionArterialDiabetesMellitus = "Hipertension_Arterial_Diabetes";
    }
    public class RegistroEncuentro
    {
        [IgnoreField]
        public int Id { get; set; }
        public string periodo { get; set; }
        public string afiliado { get; set; }
        public string tipo_registro { get; set; }
        public string cedula { get; set; }
        //public string plastico { get; set; }
        public string nombre { get; set; }
        public string tipo_visita { get; set; }
        public string etapa_condicion { get; set; }
        [ParseToDate]
        public string vigencia_condicion { get; set; }
        [ParseToDate]
        public string vigencia_condicion_dm { get; set; }
        [ParseToDate]
        public string vigencia_condicion_hta { get; set; }
        public bool fumador_activo { get; set; }
        public string nom_medicamento { get; set; }
        public bool discapacidad { get; set; }
        public bool embarazo { get; set; }
        public decimal framingHam { get; set; }
        public bool farmacos_antidepresivos { get; set; }
        public bool estatina { get; set; }
        public decimal presion_sistolica { get; set; }
        public decimal presion_diastolica { get; set; }
        [IgnoreField]
        public decimal peso_libras { get; set; }
        public decimal peso_kg { get; set; } // get from peso_libras
        public decimal pulgadas { get; set; }
        public decimal perimetro_abdominal { get; set; }
        public decimal perimetro_cadera { get; set; }
        public decimal oximetria { get; set; }
        public decimal glucosa { get; set; }
        public decimal talla_pies_pulgadas { get; set; }
        [ParseToDate]
        public string fecha_perfil_lipidico { get; set; }
        public decimal colesterol_hdl { get; set; }
        public decimal colesterol_ldl { get; set; }
        public decimal colesterol_total { get; set; }
        public decimal trigliceridos { get; set; }
        [ParseToDate]
        public string fecha_control_metabolico { get; set; }
        public decimal hemoglobina_hba1c { get; set; }
        public decimal glicemia_de_ayuno { get; set; }
        public decimal glicemia_pos_prandial { get; set; }
        [ParseToDate]
        public string fecha_funcion_renal { get; set; }
        public decimal albumina_serica { get; set; }
        public bool antidiabetico { get; set; }
        [ParseToDate]
        public string fecha_servicio { get; set; }
        public string tiempo_servicio { get; set; }
        public bool anti_hipertensivos { get; set; }
        public bool anti_agregante_plaquetario { get; set; }
        [ParseToDate]
        public string fecha_albumina { get; set; }
        public decimal creatinina { get; set; }
        [ParseToDate]
        public string fecha_analisis_orina { get; set; }
        public decimal proteinuria { get; set; }
        public decimal albuminuria { get; set; }
        public decimal creatinuria { get; set; }
        public bool depuracion_creatinina { get; set; }
        public decimal citroquimico_de_orina { get; set; }
        [ParseToDate]
        public string fecha_tiroidea { get; set; }
        public decimal tsh { get; set; }
        public decimal t4libre { get; set; }
        [ParseToDate]
        public string fecha_ferro_cinetica { get; set; }
        public decimal hemoglobina { get; set; }
        public decimal hierroserico { get; set; }
        public decimal ferritina { get; set; }
        public decimal sat_transferrida { get; set; }
        public bool hemograma { get; set; }
        [ParseToDate]
        public string fecha_metabolismo_mineral { get; set; }
        public decimal sodio { get; set; }
        [ParseToDate]
        public string fechaPotasio { get; set; }
        public decimal potasio { get; set; }
        public decimal fosforo { get; set; }
        public decimal calcio { get; set; }
        public decimal cloro { get; set; }
        public bool ecocardiograma { get; set; }
        public bool fondo_ojo { get; set; }
        public bool electrocardiograma { get; set; }
        public string especialidad { get; set; }


        [IgnoreField]
        public List<DiagnosticoEncuentro> diagnosticos { get; set; }
        [IgnoreField]
        public List<MedicoEncuentro> medicos { get; set; }
        public string otros_estudios { get; set; }
        public string otros_comentarios { get; set; }
        public bool eritropoyetina { get; set; }
        public bool vitaminad { get; set; }
        public bool suplementos_calcio { get; set; }
        public decimal vitamina_d3 { get; set; }
        public decimal bun { get; set; }
        public decimal acido_urico { get; set; }
        public decimal pth { get; set; }
        public bool ecografia_renal { get; set; }
        public decimal magnesio { get; set; }
        public decimal tfg { get; set; }

        [IgnoreField]
        public List<Referimiento> referimiento { get; set; }
        public string usuario { get; set; }

        public long prestador { get; set; }
        public decimal glicemia_prom_glucometrica { get; set; }//agregado en reg enc 17/10/2019
        public decimal glicemia_prom_prandial { get; set; } //agregado en reg enc 17/10/2019
        [IgnoreField]
        public string num_autorizacion { get; set; }
        //nuevos campos para dialisis 
        public decimal aluminio { get; set; }
        public string Acceso_Vascular { get; set; }
        public string Tiempo_Dialisis { get; set; }
        public decimal proteina_totales { get; set; }
        public decimal fosfatasa_alcalina { get; set; }
        //fin dialisis

       
    }


    public class Referimiento
    {
        public string referimiento { get; set; }
        public string contrareferimiento { get; set; }
    }


    public class MedicamentoPrescritoModel
    {
        public string diagnostico { get; set; }
        public string nombre { get; set; }
        public string Comentario { get; set; }
        public string dosis { get; set; }
        public string Presentacion { get; set; }
        public string frecuencia { get; set; }

    }

    public class AlergiasModel
    {
        public string tipoalergia { get; set; }
        public string alergicoa { get; set; }
        public string fecha { get; set; }
    }

    public class HistorialFamiliarModel
    {
        public string parentesco { get; set; }
        public string diagnostico { get; set; }
        public string fallecido { get; set; }
        public string causa { get; set; }
    }
    public class MedicamentoPluri
    {
        public int id { get; set; }
        public string descripcion { get; set; }
    }

    public class DiagnosticoEncuentro
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string fecha { get; set; }
    }
    public class Alimentos
    {
        public int codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class Situaciones
    {
        public int codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class MedicoEncuentro
    {
        public string especialidad { get; set; }
        public string fecha_visita { get; set; }
    }

    public class LineaDeTiempo
    {
        public int mes { get; set; }
        public int idRegistro { get; set; }
        public string tipo { get; set; }
        public string especialidad { get; set; }
        [IgnoreField]
        public Int32 anio { get; set; }
        [IgnoreField]
        public Boolean Pendiente { get; set; }
        [IgnoreField]
        public Boolean Nuevo { get; set; }
    }
    public class LineaDeTiempoPendiente
    {
        public string listaPendiente { get; set; }
        public int mes { get; set; }
        public string autorizacion { get; set; }
        [IgnoreField]
        public Int32 ANIO { get; set; }
    }


    public class Pluripatologico
    {
        [IgnoreField]
        public int Id { get; set; }
        public string especialidad { get; set; }
        public string periodo { get; set; }
        public string afiliado { get; set; }
        public string cedula { get; set; }
        public string nombre { get; set; }
        public string tipo_visita { get; set; }
        public string med_prescrito { get; set; }
        public string med_no_prescrito { get; set; }
        public decimal presion_sistolica { get; set; }
        public decimal presion_diastolica { get; set; }
        public decimal peso_kg { get; set; }
        public decimal pulgadas { get; set; }
        public decimal perimetro_abdominal { get; set; }
        public decimal perimetro_cadera { get; set; }
        public decimal oximetria { get; set; }
        public decimal glucosa { get; set; }
        public decimal talla_pies_pulgadas { get; set; }
        [ParseToDate]
        public string fecha_perfil_lipidico { get; set; }
        public decimal colesterol_hdl { get; set; }
        public decimal colesterol_ldl { get; set; }
        public decimal colesterol_total { get; set; }
        public decimal trigliceridos { get; set; }
        [ParseToDate]
        public string fecha_control_metabolico { get; set; }
        public decimal hemoglobina_hba1c { get; set; }
        public decimal glicemia_de_ayuno { get; set; }
        public decimal glicemia_pos_prandial { get; set; }
        
        [ParseToDate]
        public string fecha_funcion_renal { get; set; }
        public decimal albumina_serica { get; set; }
        public decimal bum { get; set; }
        [ParseToDate]
        public string fecha_albumina { get; set; }
        public decimal creatinina { get; set; }
        [ParseToDate]
        public string fecha_acido_urico { get; set; }
        public decimal acido_urico { get; set; }
        [ParseToDate]
        public string fecha_analisis_orina { get; set; }
        public decimal proteinuria { get; set; }
        public decimal albuminuria { get; set; }
        public decimal creatinuria { get; set; }
        public bool depuracion_creatinina { get; set; }
        public decimal citroquimico_de_orina { get; set; }
        [ParseToDate]
        public string fecha_tiroidea { get; set; }
        public decimal tsh { get; set; }
        public decimal t4libre { get; set; }
        public decimal t3 { get; set; }
        [ParseToDate]
        public string fecha_ferro_cinetica { get; set; }
        public decimal hemoglobina { get; set; }
        public decimal hierroserico { get; set; }
        public decimal ferritina { get; set; }
        public decimal sat_transferrida { get; set; }
        public bool hemograma { get; set; }
        public decimal tp { get; set; }
        public decimal ttp { get; set; }
        public decimal inr { get; set; }
        public string Anticuerpos_antinucleares { get; set; }
        public decimal ige { get; set; }
        [ParseToDate]
        public string fecha_metabolismo_mineral { get; set; }
        public decimal sodio { get; set; }
        [ParseToDate]
        public string fechaPotasio { get; set; }
        public decimal potasio { get; set; }
        public decimal fosforo { get; set; }
        public decimal calcio { get; set; }
        public decimal cloro { get; set; }
        public decimal pth { get; set; }
        public bool ecocardiograma { get; set; }
        public bool fondo_ojo { get; set; }
        public bool electrocardiograma { get; set; }
        [ParseToDate]
        public string fec_ult_ini_hepatitis_b { get; set; }
        [ParseToDate]
        public string fec_ult_ini_gripe_inf { get; set; }
        [ParseToDate]
        public string fec_ult_ini_neumonia { get; set; }
        public bool vacuna_hepatitis_b { get; set; }
        public bool vacuna_influencia { get; set; }
        public bool vacuna_nuemococo { get; set; }
        public bool ecografiaAbdominal { get; set; }
        public bool angiografiaCerebral { get; set; }
        public bool puncionLumbar { get; set; }
        public bool resonanciaMagnetica { get; set; }
        public bool endoscopia { get; set; }
        public bool espirometria { get; set; }
        public bool ecografiaRenal { get; set; }
        public bool electroefalograma { get; set; }
        public bool tomografiaComputalizada { get; set; }
        public bool colonoscopia { get; set; }
        public string otros_estudios { get; set; }
        public decimal vitaminad3 { get; set; }

        public decimal aso { get; set; }
        public decimal glicemia_prom_glucometrica { get; set; }
        public decimal glicemia_prom_prandial { get; set; }
        public bool hipoglicemia { get; set; }
        public bool ajustotratamiento { get; set; }
        public decimal tfg { get; set; }
        public string tabaquismo { get; set; }
        public decimal magnesio { get; set; }

        public decimal cantidad_tabaquismo { get; set; }
        public string frecuencia_tabaquismo { get; set; }
        public string duracion_tabaquismo { get; set; }
        public string fecha_dejo_tabaquismo { get; set; }
        public string alcohol { get; set; }
        public decimal cantidad_alcohol { get; set; }
        public string frecuencia_alcohol { get; set; }
        public string duracion_alcohol { get; set; }
        public string fecha_dejo_alcohol { get; set; }
        public string presentacion_alcohol { get; set; }
        public string Presentacion_tabaquismo { get; set; }

        [IgnoreField]
        public List<DiagnosticoEncuentro> diagnosticos { get; set; }
        [IgnoreField]
        public List<MedicamentoPrescritoModel> medicamentos_prescritos { get; set; }
        [IgnoreField]
        public List<AlergiasModel> Alergias_historico { get; set; }
        [IgnoreField]
        public List<HistorialFamiliarModel> Familiar_historico { get; set; }
        [IgnoreField]
        public List<Referimiento> referimiento { get; set; }
        //public string fecha_servicio { get; set; }
        //public string tiempo_servicio { get; set; }
        public string Comentario_Consulta { get; set; }
        public string usuario { get; set; }
        public long prestador { get; set; }

        [IgnoreField]
        public string fecha_servicio { get; set; }
        [IgnoreField]
        public string num_autorizacion { get; set; }
        public bool hta_bata_blanca { get; set; }

        //campos nuevos paliativo

        public string frecuencia_cardiaca { get; set; }
        
        public string frecuencia_resp { get; set; }
        
        public string saturacion_o2 { get; set; }
       
        public string temperatura { get; set; }
        
        public string opioides { get; set; }
        public decimal tgo { get; set; }
        public decimal tgp { get; set; }


        [ParseToDate]
        public string fecha_Fallecimiento { get; set; }
        public string lugar_fallecimiento { get; set; }
        [IgnoreField]
        public List<DiagnosticoEncuentro> diagnosticosDefuncion { get; set; }

        [IgnoreField]
        public List<EscalaEsas> escalaEsas { get; set; }
        //fin campos paliativo


    }

    
    //escala esas para paliativo
    public class EscalaEsas
    {
       // public string codigo { get; set; }
        public string descripcion { get; set; }
        public string valor { get; set; }
    }

    //seguimiento telefonico
    public class SeguimientoTelefonico
    {
        [IgnoreField]
        public int Id { get; set; }
        public string periodo { get; set; }
        public string afiliado { get; set; }
        public string tipo_registro { get; set; }
        public string cedula { get; set; }
        //public string plastico { get; set; }
        public string nombre { get; set; }
        public string tipo_visita { get; set; }
        public string etapa_condicion { get; set; }
        [ParseToDate]
        public string vigencia_condicion { get; set; }
        [ParseToDate]
        public string vigencia_condicion_dm { get; set; }
        [ParseToDate]
        public string vigencia_condicion_hta { get; set; }
        public bool fumador_activo { get; set; }
        public string nom_medicamento { get; set; }
        public bool discapacidad { get; set; }
        public bool embarazo { get; set; }
        public decimal framingHam { get; set; }
        public bool farmacos_antidepresivos { get; set; }
        public bool estatina { get; set; }
        public decimal presion_sistolica { get; set; }
        public decimal presion_diastolica { get; set; }
        [IgnoreField]
        public decimal peso_libras { get; set; }
        public decimal peso_kg { get; set; } // get from peso_libras
        public decimal pulgadas { get; set; }
        public decimal perimetro_abdominal { get; set; }
        public decimal perimetro_cadera { get; set; }
        public decimal oximetria { get; set; }
        public decimal glucosa { get; set; }
        public decimal talla_pies_pulgadas { get; set; }
        [ParseToDate]
        public string fecha_perfil_lipidico { get; set; }
        public decimal colesterol_hdl { get; set; }
        public decimal colesterol_ldl { get; set; }
        public decimal colesterol_total { get; set; }
        public decimal trigliceridos { get; set; }
        [ParseToDate]
        public string fecha_control_metabolico { get; set; }
        public decimal hemoglobina_hba1c { get; set; }
        public decimal glicemia_de_ayuno { get; set; }
        public decimal glicemia_pos_prandial { get; set; }
        [ParseToDate]
        public string fecha_funcion_renal { get; set; }
        public decimal albumina_serica { get; set; }
        public bool antidiabetico { get; set; }
       
        public bool anti_hipertensivos { get; set; }
        public bool anti_agregante_plaquetario { get; set; }
        [ParseToDate]
        public string fecha_albumina { get; set; }
        public decimal creatinina { get; set; }
        [ParseToDate]
        public string fecha_analisis_orina { get; set; }
        public decimal proteinuria { get; set; }
        public decimal albuminuria { get; set; }
        public decimal creatinuria { get; set; }
        public bool depuracion_creatinina { get; set; }
        public decimal citroquimico_de_orina { get; set; }
        [ParseToDate]
        public string fecha_tiroidea { get; set; }
        public decimal tsh { get; set; }
        public decimal t4libre { get; set; }
        [ParseToDate]
        public string fecha_ferro_cinetica { get; set; }
        public decimal hemoglobina { get; set; }
        public decimal hierroserico { get; set; }
        public decimal ferritina { get; set; }
        public decimal sat_transferrida { get; set; }
        public bool hemograma { get; set; }
        [ParseToDate]
        public string fecha_metabolismo_mineral { get; set; }
        public decimal sodio { get; set; }
        [ParseToDate]
        public string fechaPotasio { get; set; }
        public decimal potasio { get; set; }
        public decimal fosforo { get; set; }
        public decimal calcio { get; set; }
        public decimal cloro { get; set; }
        public bool ecocardiograma { get; set; }
        public bool fondo_ojo { get; set; }
        public bool electrocardiograma { get; set; }
        public string especialidad { get; set; }

        [ParseToDate]
        public string fecha_servicio { get; set; }
        public string tiempo_servicio { get; set; }
        [IgnoreField]
        public List<DiagnosticoEncuentro> diagnosticos { get; set; }
        [IgnoreField]
        public List<DiagnosticoEncuentro> diagnosticosPaliativo { get; set; }
        [IgnoreField]
        public List<Alimentos> alimentos { get; set; }
        [IgnoreField]
        public List<Situaciones> Situaciones { get; set; }
        public string Medicamentos_no_recetados { get; set; }
        public string explique_no_recetados { get; set; }
        public string explique_problemas { get; set; }
        public string Medicamento { get; set; }
        
        public string usuario { get; set; }

        public long prestador { get; set; }

        [IgnoreField]
        public List<MedicoEncuentro> medicos { get; set; }
        public string otros_estudios { get; set; }
        public string otros_comentarios { get; set; }
        public bool eritropoyetina { get; set; }
        public bool vitaminad { get; set; }
        public bool suplementos_calcio { get; set; }
        public decimal vitamina_d3 { get; set; }
        public decimal bun { get; set; }
        public decimal acido_urico { get; set; }
        public decimal pth { get; set; }
        public bool ecografia_renal { get; set; }
        public decimal magnesio { get; set; }
        public decimal tfg { get; set; }

        [IgnoreField]
        public List<Referimiento> referimiento { get; set; }
       
        public decimal glicemia_prom_glucometrica { get; set; }//agregado en reg enc 17/10/2019
        public decimal glicemia_prom_prandial { get; set; } //agregado en reg enc 17/10/2019
        [IgnoreField]
        public string num_autorizacion { get; set; }
        //nuevos campos para dialisis 
        public decimal aluminio { get; set; }
        public string Acceso_Vascular { get; set; }
        public string Tiempo_Dialisis { get; set; }
        public decimal proteina_totales { get; set; }
        public decimal fosfatasa_alcalina { get; set; }
        //fin dialisis

        [IgnoreField]
        public List<EscalaEsas> escalaEsas { get; set; }
    }


    //fin seguimiento telefonico

    public class DatosDiagAlert
    {
        public string nombre { get; set; }
        public string plastico { get; set; }
        public string cedula { get; set; }
        public string programa { get; set; }
        public string prestador { get; set; }
        public string usuario { get; set; }
        public string diagnostico { get; set; }
        public List<string> telefonos { get; set; }
    }

}