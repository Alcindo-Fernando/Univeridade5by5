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



        public void updateAllMatricula(int idMatricula, int ano, int semestre, string status, int fkAluno)
        {

            try
            {
                Connection.Open();

                string query = $"""
                        update matricula 
                        set ano = @ano, semestre = @semestre, [status] = @status, fk_aluno = @fkAluno
                        where id_matricula = @idMatricula;
                    """;


                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@semestre", semestre);
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@fkAluno", fkAluno);
                command.Parameters.AddWithValue("@idMatricula", idMatricula);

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


        public void updateAnoMatricula(int idMatricula, int ano)
        {

            try
            {
                Connection.Open();

                string query = $"""
                        update matricula 
                        set ano = @ano
                        where id_matricula = @idMatricula;
                    """;


                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@idMatricula", idMatricula);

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



        public void updateSemestreMatricula(int idMatricula, int semestre)
        {

            try
            {
                Connection.Open();

                string query = $"""
                        update matricula 
                        set semestre = @semestre
                        where id_matricula = @idMatricula;
                    """;


                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@semestre", semestre);
                command.Parameters.AddWithValue("@idMatricula", idMatricula);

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


        public void updateStatusMatricula(int idMatricula,string status)
        {

            try
            {
                Connection.Open();

                string query = $"""
                        update matricula 
                        set [status] = @status
                        where id_matricula = @idMatricula;
                    """;


                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@idMatricula", idMatricula);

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


        public void updateFkAlunoMatricula(int idMatricula, int fkAluno)
        {

            try
            {
                Connection.Open();

                string query = $"""
                        update matricula 
                        set fk_aluno = @fkAluno
                        where id_matricula = @idMatricula;
                    """;


                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@fkAluno", fkAluno);
                command.Parameters.AddWithValue("@idMatricula", idMatricula);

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

        public List<Matricula> LerMatriculas()
        {
            List<Matricula> matriculas = new();

            try
            {

                Connection.Open();

                string query = $"""
                        select id_matricula, ano, semestre, [status], fk_aluno from matricula
                    """;
                SqlCommand command = new(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int ano = reader.GetInt32(1);
                    int semestre = reader.GetInt32(2);
                    string status = reader.GetString(3);
                    int fkAluno = reader.GetInt32(4);

                    Matricula matricula = new Matricula(id, ano , semestre, status, fkAluno);
                    matriculas.Add(matricula);
                }



            }catch(SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }

            return matriculas;
        }


        public static void MostrarMatriculas() 
        {
            MatriculaRepository matriculaRepository = new();
            foreach (var matricula in matriculaRepository.LerMatriculas())
            {
                Console.WriteLine(matricula);
            }
        }


        public List<Matricula> RetornarMatriculasPorRa(int fkAluno)
        {
            List<Matricula> matriculas = new();

            try
            {

                Connection.Open();
                string query = $"""
                        select id_matricula, ano, semestre, status 
                        from matricula 
                        where fk_aluno = @fkAluno
                    """;
                SqlCommand command = new(query, Connection);
                command.Parameters.AddWithValue("@fkAluno", fkAluno);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {

                    int id = reader.GetInt32(0);
                    int ano = reader.GetInt32(1);
                    int semestre = reader.GetInt32(2);
                    string status = reader.GetString(3);

                    Matricula matricula = new Matricula(id, ano, semestre, status);
                    matriculas.Add(matricula);

                }

            }catch(SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }

            return matriculas;
        }


        public static void MostarMatriculasPorRa(int RA)
        { MatriculaRepository matriculaRepository = new();
            foreach (var matricula in matriculaRepository.RetornarMatriculasPorRa(RA))
            {
                Console.WriteLine(matricula);
            }
            
        }




    }
}