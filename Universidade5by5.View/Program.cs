using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


var d = new Disciplina("DW", "dev Web", "Desenvolvimento WebService", 80);

var m = new Matricula(2026, 2, 124567);

//DisciplinaRepository disciplinaRepository = new DisciplinaRepository();


MatriculaRepository matriculaRepository = new MatriculaRepository();


//disciplinaRepository.InsertDisciplina(d);

//matriculaRepository.InsertMatricula(m);


//List<Phone> phones = new List<Phone>
//{
//    new Phone(33555566, "Celular"),
//    new Phone(76543210, "Celular"),
//    new Phone(33445566, "Residencial")

//};

//var s = new Student(89765, "PDIDDY", "9532523453", phones);
//studentRepository.InsertStudent(s);

//foreach(var student in studentRepository.ShowStudentsWhithPhone())
//{
//    Console.WriteLine(student);
//}

StudentRepository studentRepository = new StudentRepository();

DisciplinaRepository disciplinaRepository = new();

//foreach(var student in studentRepository.SearchStudentWithRA(10982))
//{
//    Console.WriteLine(student);
//}

//studentRepository.UpdateAllStudent(10982, "Vladimir", "48675311199");

//studentRepository.UpdateNameStudent(10982, "Clodoaldo");

//studentRepository.UpdateCpfStudent(10982, "48675399911");

//studentRepository.DeleteStudent(8888);

//StudentRepository.ShowSerachRA(89765);

//disciplinaRepository.UpdateAllDisciplinas("BD", "Banco de Bagos", "Aula de bagos", 60);

//disciplinaRepository.UpdateNomeDisciplinas("BD","Bagos de banco");

//disciplinaRepository.UpdateEmentaDisciplinas("BD","Bagos nos bancos");

//disciplinaRepository.UpdateCargaHorariaDisciplinas("DW", 120);

//disciplinaRepository.DeletarDisciplina("DW");

//DisciplinaRepository.MostrarDisciplinas();

//matriculaRepository.updateAllMatricula(5, 2025, 1, "I", 3084754);

//MatriculaRepository.MostrarMatriculas();

//MatriculaRepository.MostarMatriculasPorRa(3084754);

DisciplinaMatriculaRepository disciplinaMatriculaRepository = new();

//DisciplinaMatricula disciplinaMatricula = new(3, "BD");

//disciplinaMatriculaRepository.InsertDisciplinaMatricula(disciplinaMatricula);

//disciplinaMatriculaRepository.updateNota1(2, 5.7m);
//disciplinaMatriculaRepository.updateNota2(2, 8.3m);
//disciplinaMatriculaRepository.updateSub(1, 6.0m);

disciplinaMatriculaRepository.updateFaltas(2, 5);

DisciplinaMatriculaRepository.mostrarDisciplinaMatricula();



