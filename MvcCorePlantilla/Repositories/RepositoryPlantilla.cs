using Microsoft.Data.SqlClient;
using MvcCorePlantilla.Models;
using System.Data;

#region STORED_PROCEDURES
/* create procedure SP_PLANTILLA_UPSERT
(@idhospital INT, @idsala INT, @idempleado INT, @apellido NVARCHAR(50), @funcion NVARCHAR(50), @turno NVARCHAR(50), @salario INT)
as
	declare @cuenta INT
	select @cuenta = COUNT(EMPLEADO_NO) from PLANTILLA where EMPLEADO_NO = @idempleado
	if (@cuenta <> 0)
	begin
		update PLANTILLA
			set HOSPITAL_COD = @idhospital, SALA_COD = @idsala, APELLIDO = @apellido, FUNCION = @funcion, T = @turno, SALARIO = @salario
				where EMPLEADO_NO = @idempleado
	end
	else
	begin
		insert into PLANTILLA values(@idhospital, @idsala, @idempleado, @apellido, @funcion, @turno, @salario)
	end
go
*/
#endregion

namespace MvcCorePlantilla.Repositories
{
    public class RepositoryPlantilla
    {
        private DataTable tablaPlantilla;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryPlantilla()
        {
            string connectionString = @"Data Source=PC_JULIO\DEVELOPER;Initial Catalog=HOSPITAL;User ID=SA;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;

            string sql = "select * from PLANTILLA";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, this.cn);
            this.tablaPlantilla = new DataTable();
            adapter.Fill(tablaPlantilla);
        }

        public List<string> GetFunciones()
        {
            var consulta = (from datos in this.tablaPlantilla.AsEnumerable() select datos.Field<string>("FUNCION")).Distinct();

            return consulta.ToList();
        }

        public ResumenPlantilla GetInformacionFuncion(string funcion)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           where datos.Field<string>("FUNCION") == funcion
                           select datos;

            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {

                List<Trabajador> trabajadores = new List<Trabajador>();

                int suma = consulta.Sum(t => t.Field<int>("SALARIO"));
                double media = consulta.Average(t => t.Field<int>("SALARIO"));
                int maximo = consulta.Max(t => t.Field<int>("SALARIO"));

                foreach (var row in consulta)
                {
                    Trabajador trabajador = new Trabajador
                    {
                        IdEmpleado = row.Field<int>("EMPLEADO_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Funcion = row.Field<string>("FUNCION"),
                        Turno = row.Field<string>("T"),
                        Salario = row.Field<int>("SALARIO"),
                        IdHospital = row.Field<int>("HOSPITAL_COD"),
                        IdSala = row.Field<int>("SALA_COD")
                    };

                    trabajadores.Add(trabajador);
                }

                ResumenPlantilla resumen = new ResumenPlantilla
                {
                    SumaSalarial = suma,
                    MediaSalarial = media,
                    MaximoSalarial = maximo,
                    ListaTrabajadores = trabajadores
                };

                return resumen;
            }
        }

        public Trabajador GetTrabajadorById(int idEmpleado)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           where datos.Field<int>("EMPLEADO_NO") == idEmpleado
                           select datos;

            var row = consulta.First();

            Trabajador trabajador = new Trabajador
            {
                IdEmpleado = row.Field<int>("EMPLEADO_NO"),
                Apellido = row.Field<string>("APELLIDO"),
                Funcion = row.Field<string>("FUNCION"),
                Turno = row.Field<string>("T"),
                Salario = row.Field<int>("SALARIO"),
                IdHospital = row.Field<int>("HOSPITAL_COD"),
                IdSala = row.Field<int>("SALA_COD")
            };

            return trabajador;

        }

        public async Task UpsertTrabajadorAsync(int idEmpleado, string apellido, string funcion, string turno, int salario, int idSala, int idHospital)
        {
            string sql = "SP_PLANTILLA_UPSERT";

            this.com.Parameters.AddWithValue("@idhospital", idHospital);
            this.com.Parameters.AddWithValue("@idsala", idSala);
            this.com.Parameters.AddWithValue("@idempleado", idEmpleado);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@funcion", funcion);
            this.com.Parameters.AddWithValue("@turno", turno);
            this.com.Parameters.AddWithValue("@salario", salario);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }

        public async Task DeleteTrabajadorByIdAsync(int idEmpleado)
        {
            string sql = "delete from PLANTILLA where EMPLEADO_NO = @idempleado";

            this.com.Parameters.AddWithValue("@idempleado", idEmpleado);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }
    }
}