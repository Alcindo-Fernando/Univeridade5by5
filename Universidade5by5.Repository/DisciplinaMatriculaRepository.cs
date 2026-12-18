using Microsoft.Data.SqlClient;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class DisciplinaMatriculaRepository
    {

        public SqlConnection Connection { get; set; }

        public DisciplinaMatriculaRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertDisciplinaMatricula(DisciplinaMatricula disciplinaMatricula)
        {
            try
            {
                int idM = disciplinaMatricula.IdMatricula;
                string siglaD = disciplinaMatricula.disciplina;

                Connection.Open();

                string query = $"""
                        exec SP_CadastrarMatriculaDisciplina @idM, @siglaD;
                    """;

                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@idM", idM);
                command.Parameters.AddWithValue("@siglaD", siglaD);

                command.ExecuteNonQuery();

                return true;

            }catch(SqlException ex)
            {
                Console.WriteLine(ex);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }


        public void updateNota1(int Id,decimal nota)
        {
            try
            {

                Connection.Open();

                string query = $"""
                        update disciplina_matricula
                        set nota1 = @nota
                        where id_dp = @Id;
                    """;

                SqlCommand command = new(query, Connection);
                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@nota", nota);

                command.ExecuteNonQuery();

            }catch(SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }
        }

        public void updateNota2(int Id, decimal nota)
        {
            try
            {

                Connection.Open();

                string query = $"""
                        update disciplina_matricula
                        set nota2 = @nota
                        where id_dp = @Id;
                    """;

                SqlCommand command = new(query, Connection);
                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@nota", nota);

                command.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }
        }


        public void updateSub(int Id, decimal nota)
        {
            try
            {

                Connection.Open();

                string query = $"""
                        update disciplina_matricula
                        set sub = @nota
                        where id_dp = @Id;
                    """;

                SqlCommand command = new(query, Connection);
                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@nota", nota);

                command.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }
        }

        public void updateFaltas(int Id, int faltas)
        {
            try
            {

                Connection.Open();

                string query = $"""
                        update disciplina_matricula
                        set faltas = @faltas
                        where id_dp = @Id;
                    """;

                SqlCommand command = new(query, Connection);
                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@faltas", faltas);

                command.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<DisciplinaMatricula> LerDisciplinaMatriculas()
        {
            List<DisciplinaMatricula> disMatriculas = new();

            try
            {
                Connection.Open();

                string query = $"""
                        select id_dp, faltas, nota1, nota2, sub, medial_final, situacao, fk_disciplina, fk_matricula
                        from disciplina_matricula;
                    """;
                SqlCommand command = new(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int idDp = reader.GetInt32(0);
                    int faltas = reader.GetInt32(1);
                    decimal? nota1 = reader.IsDBNull(2) ? (decimal?)null : reader.GetDecimal(2);
                    decimal? nota2 = reader.IsDBNull(3) ? (decimal?)null : reader.GetDecimal(3);
                    decimal? sub = reader.IsDBNull(4) ? (decimal?)null : reader.GetDecimal(4);
                    decimal? mediaFinal = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
                    string? situacao = reader.IsDBNull(6) ? (string?)null : reader.GetString(6);
                    string fkDis = reader.GetString(7);
                    int fkMat = reader.GetInt32(8);

                    DisciplinaMatricula disMat = new();
                    disMat.IdDp = idDp;
                    disMat.disciplina = fkDis;
                    disMat.IdMatricula = fkMat;
                    disMat.Faltas = faltas;
                    disMat.Nota1 = nota1;
                    disMat.Nota2 = nota2;
                    disMat.Sub = sub;
                    disMat.Mediafinal = mediaFinal;
                    disMat.Situacao = situacao;

                    disMatriculas.Add(disMat);

                }

            }catch(SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }
            return disMatriculas;
        }

        public static void mostrarDisciplinaMatricula()
        {
            DisciplinaMatriculaRepository disciplinaMatriculaRepository = new();

            Console.WriteLine($"| {"IdDp",-6} | {"Matrícula",-9} | {"Disciplina",-20} | {"Faltas",-6} | {"Nota1",-5} | {"Nota2",-5} | {"Sub",-5} | {"Média",-5} | {"Situação",-12} |\n");
            foreach (var disMat in disciplinaMatriculaRepository.LerDisciplinaMatriculas())
            {
                Console.WriteLine(disMat);
            }
        }



    }
}
