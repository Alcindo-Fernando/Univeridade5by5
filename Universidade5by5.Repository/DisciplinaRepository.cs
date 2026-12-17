

using Microsoft.Data.SqlClient;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class DisciplinaRepository
    {

        public SqlConnection Connection { get; set; }

        public DisciplinaRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertDisciplina(Disciplina disciplina)
        {

            try
            {

                Connection.Open();

                string query = "exec sp_cadastrar_disciplina @psigla, @pnome, @pementa, @pcarga_horaria";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@psigla", disciplina.Sigla);
                command.Parameters.AddWithValue("@pnome", disciplina.Nome);
                command.Parameters.AddWithValue("@pementa", disciplina.Ementa);
                command.Parameters.AddWithValue("@pcarga_horaria", disciplina.cargaHoraria);

                command.ExecuteNonQuery();

                return true;

            }catch(SqlException e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }

        }


        public List<Disciplina> LerDisciplinas()
        {

            List<Disciplina> disciplinas = new();

            try
            {

                Connection.Open();

                string query = $"""
                        select sigla, nome, ementa, carga_horaria 
                        from disciplina;
                    """;
                SqlCommand command = new(query, Connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {

                    string sigla = reader.GetString(0);
                    string nome = reader.GetString(1);
                    string ementa = reader.GetString(2);
                    int cargaH = reader.GetInt32(3);

                    Disciplina disciplina = new(sigla, nome, ementa, cargaH);

                    disciplinas.Add(disciplina);

                }

            }
            catch(SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }
            return disciplinas;

        }


        public static void MostrarDisciplinas()
        {
            DisciplinaRepository disciplina = new();
            foreach(var dis in disciplina.LerDisciplinas())
            {
                Console.WriteLine(dis);
            }
        }


        public void UpdateAllDisciplinas(string sigla, string nome, string ementa, int cargaH)
        {
            try
            {
                Connection.Open();

                string query = $"""
                        update disciplina
                            set nome = @nome, ementa = @ementa, carga_horaria = @cargaH
                        where sigla = @sigla
                    """;

                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@ementa", ementa);
                command.Parameters.AddWithValue("@cargaH", cargaH);
                command.Parameters.AddWithValue("@sigla", sigla);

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

        public void UpdateNomeDisciplinas(string sigla, string nome)
        {
            try
            {
                Connection.Open();

                string query = $"""
                        update disciplina
                            set nome = @nome
                        where sigla = @sigla
                    """;

                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@sigla", sigla);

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

        public void UpdateEmentaDisciplinas(string sigla, string ementa)
        {
            try
            {
                Connection.Open();

                string query = $"""
                        update disciplina
                            set ementa = @ementa
                        where sigla = @sigla
                    """;

                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@ementa", ementa);
                command.Parameters.AddWithValue("@sigla", sigla);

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

        public void UpdateCargaHorariaDisciplinas(string sigla, int cargaH)
        {
            try
            {
                Connection.Open();

                string query = $"""
                        update disciplina
                            set carga_horaria = @cargaH
                        where sigla = @sigla
                    """;

                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("@cargaH", cargaH);
                command.Parameters.AddWithValue("@sigla", sigla);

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

        public void DeletarDisciplina(string sigla)
        {
            try
            {
                Connection.Open();

                string query = $"""
                        delete disciplina
                        where sigla = @sigla;
                    """;
                SqlCommand command = new(query, Connection);
                command.Parameters.AddWithValue("sigla", sigla);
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

    }
}
