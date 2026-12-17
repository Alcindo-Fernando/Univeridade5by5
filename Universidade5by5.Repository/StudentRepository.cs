using Microsoft.Data.SqlClient;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();

                if (student.Phones == null)
                {

                    string query = "Exec sp_cadastrar_aluno @pRA, @pNome, @pCPF;";

                    //string query = "INSERT INTO Aluno (RA, Nome, CPF) VALUES (@RA, @Nome, @CPF)";

                    SqlCommand command = new SqlCommand(query, Connection);

                    command.Parameters.AddWithValue("@pRA", student.RA);
                    command.Parameters.AddWithValue("@pNome", student.Name);
                    command.Parameters.AddWithValue("@pCPF", student.CPF);

                    command.ExecuteNonQuery();

                    return true;

                }
                else
                {
                    string query = "Exec sp_cadastrar_aluno @pRA, @pNome, @pCPF, @ptelefone, @pTipoTelefone;";

                    SqlCommand command = new SqlCommand(query, Connection);

                    foreach (var phone in student.Phones)
                    {
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@pRA", student.RA);
                        command.Parameters.AddWithValue("@pNome", student.Name);
                        command.Parameters.AddWithValue("@pCPF", student.CPF);

                        command.Parameters.AddWithValue("@ptelefone", phone.Number);
                        command.Parameters.AddWithValue("@pTipoTelefone", phone.Type);

                        command.ExecuteNonQuery();
                    }
                    return true;

                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }


        public List<Student> ShowStudentsWhithPhone()
        {
            List<Student> students = new List<Student>();

            try
            {

                Connection.Open();
                string query = "Select a.RA, a.nome, a.cpf, t.numero, t.tipo from aluno a left join telefone t " +
                    "on a.RA = t.Fk_aluno;";

                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();



                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string nome = reader.GetString(1);
                    string cpf = reader.GetString(2);
                    if (reader.IsDBNull(3))
                    {
                        Student student = new Student(ra, nome, cpf);
                        students.Add(student);
                    }
                    else
                    {
                        long numero = reader.GetInt32(3);
                        string tipo = reader.GetString(4);

                        Student student = new Student(ra, nome, cpf, numero, tipo);
                        students.Add(student);

                    }
                }

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);

            }
            finally
            {

                Connection.Close();

            }

            return students;
        }


        public List<Student> SearchStudentWithRA(int RA)
        {

            List<Student> students = new();

            try
            {

                Connection.Open();
                string query = "Select a.RA, a.nome, a.cpf, t.numero, t.tipo from aluno a left join telefone t " +
                    "on a.RA = t.Fk_aluno " +
                    $"where a.Ra = {RA};";

                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string nome = reader.GetString(1);
                    string cpf = reader.GetString(2);
                    if (reader.IsDBNull(3))
                    {
                        Student student = new Student(ra, nome, cpf);

                        students.Add(student);


                    }
                    else
                    {
                        long numero = reader.GetInt32(3);
                        string tipo = reader.GetString(4);

                        Student student = new Student(ra, nome, cpf, numero, tipo);
                        students.Add(student);

                    }
                }





            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }

            return students;

        }


        public static void ShowSerachRA(int RA)
        {

            StudentRepository studentRepository = new StudentRepository();

            foreach (var student in studentRepository.SearchStudentWithRA(RA))
            {
                Console.WriteLine(student);
            }

        }


        public void UpdateAllStudent(int RA, string nome, string cpf)
        {
            try
            {

                Connection.Open();

                string query = $"""
                    update aluno 
                    set nome = @nome, cpf = @cpf
                    where ra = @RA; 

                    """;

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("nome", nome);
                command.Parameters.AddWithValue("cpf", cpf);
                command.Parameters.AddWithValue("RA", RA);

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

        public void UpdateNameStudent(int RA, string nome)
        {
            try
            {

                Connection.Open();

                string query = $"""
                    update aluno 
                    set nome = @nome
                    where ra = @RA; 

                    """;

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("nome", nome);
                command.Parameters.AddWithValue("RA", RA);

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


        public void UpdateCpfStudent(int RA, string cpf)
        {
            try
            {

                Connection.Open();

                string query = $"""
                    update aluno 
                    set cpf = @cpf
                    where ra = @RA; 

                    """;

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("cpf", cpf);
                command.Parameters.AddWithValue("RA", RA);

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



        public Student SearchStudentWithRAuUiqueTable(int RA)
        {

            Student student = new();

            try
            {

                Connection.Open();
                string query = "Select RA, nome, cpf from aluno " +
                    $"where Ra = {RA};";



                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string nome = reader.GetString(1);
                    string cpf = reader.GetString(2);

                    student.Name = nome;
                    student.CPF = cpf;
                    student.RA = ra;
                }



                string queryTelefone = "Select numero, tipo from telefone " +
                    $"where fk_aluno = {RA};";
                reader.Close();

                command = new SqlCommand(queryTelefone, Connection);

                reader = command.ExecuteReader();

                List<Phone> phones = new();
                while (reader.Read())
                {
                    int numero = reader.GetInt32(0);
                    string tipo = reader.GetString(1);
                    Phone phone = new();

                    phone.Number = numero;
                    phone.Type = tipo;

                    phones.Add(phone);

                }

                student.Phones = phones;


            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                Connection.Close();
            }

            return student;

        }


        public void DeleteStudent(int RA)
        {
            Student student = SearchStudentWithRAuUiqueTable(RA);

            try
            {

                Connection.Open();


                if (student.Phones != null)
                {
                    string queryTelefone = $"""

                            delete telefone where
                            fk_aluno = {RA};

                        """;
                    SqlCommand commandTelefone = new(queryTelefone, Connection);

                    commandTelefone.Parameters.AddWithValue("fk_aluno", RA);

                    commandTelefone.ExecuteNonQuery();

                }


                string query = $"""
                        delete aluno where ra = {RA};
                    """;

                SqlCommand command = new(query, Connection);

                command.Parameters.AddWithValue("ra", RA);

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

    }
}
