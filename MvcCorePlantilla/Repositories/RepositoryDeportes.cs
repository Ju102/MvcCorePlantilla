using Microsoft.Data.SqlClient;
using MvcCorePlantilla.Models;
using System.Data;

#region STORED_PROCEDURES
//create view V_INFO_USUARIOSTAJAMAR
//as
//	select U.IDUSUARIO, CONCAT(U.NOMBRE, ' ', U.APELLIDOS) as NOMBRE_COMPLETO, U.EMAIL, U.IMAGEN,
//        A.nombre as ACTIVIDAD,
//        I.quiere_ser_capitan as CAPITAN, I.fecha_inscripcion as FECHA,
//        C.NOMBRE  AS NOMBRE_CURSO
//			from USUARIOSTAJAMAR as U
//				INNER JOIN CURSOSTAJAMAR AS C ON U.IDCURSO = C.IDCURSO
//				INNER JOIN INSCRIPCIONES AS I ON U.IDUSUARIO = I.id_usuario
//				INNER JOIN EVENTO_ACTIVIDADES AS EA ON I.IdEventoActividad = EA.IdEventoActividad
//				INNER JOIN ACTIVIDADES AS A ON EA.IdActividad = A.id_actividad
//go
#endregion

namespace MvcCorePlantilla.Repositories
{
    public class RepositoryDeportes
    {
        private DataTable tablaDeportes;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryDeportes()
        {
            string connectionString = @"Data Source=PC_JULIO\DEVELOPER;Initial Catalog=RETO_PRACTICA;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;

            string sql = "select * from V_INFO_USUARIOSTAJAMAR";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, this.cn);
            this.tablaDeportes = new DataTable();
            adapter.Fill(this.tablaDeportes);
        }

        public List<Usuario> GetListaUsuarios()
        {
            var consulta = from data in this.tablaDeportes.AsEnumerable() select data;

            if (consulta.Count() == 0)
            {
                return null;
            } else
            {
                List<Usuario> usuarios = new List<Usuario>();

                foreach(var row in consulta)
                {
                    Usuario user = new Usuario()
                    {
                        IdUsuario = row.Field<int>("IDUSUARIO"),
                        NombreCompleto = row.Field<string>("NOMBRE_COMPLETO"),
                    };

                    usuarios.Add(user);
                }

                return usuarios;
            }
        }

        public Usuario GetUsuarioById(int id)
        {
            var consulta = from data in this.tablaDeportes.AsEnumerable()
                           where data.Field<int>("IDUSUARIO") == id
                           select data;

            var row = consulta.First();

            Usuario user = new Usuario()
            {
                IdUsuario = row.Field<int>("IDUSUARIO"),
                NombreCompleto = row.Field<string>("NOMBRE_COMPLETO"),
                Email = row.Field<string>("EMAIL"),
                ImagenURL = row.Field<string>("IMAGEN"),
                ActividadInscrita = row.Field<string>("ACTIVIDAD"),
                Capitan = row.Field<bool>("CAPITAN"),
                FechaActividad = row.Field<DateTime>("FECHA"),
                Curso = row.Field<string>("NOMBRE_CURSO")
            };

            return user;
        } 
    }
}
