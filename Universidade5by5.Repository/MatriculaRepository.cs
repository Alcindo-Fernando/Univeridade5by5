using Microsoft.Data.SqlClient;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class MatriculaRepository
    {

        public SqlConnection Connection { get; set; }

        public MatriculaRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertMatricula(Matricula matricula)
        {

            try
            {

                Connection.Open();

                string query = "exec sp_cadastrar_matricula @pano, @psemestre, @pfk_aluno";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@pano", matricula.Ano);
                command.Parameters.AddWithValue("@psemestre", matricula.Semestre);
                command.Parameters.AddWithValue("@pfk_aluno", matricula.FkAluno);
                

                command.ExecuteNonQuery();

                return true;

            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }

        }


    }
}