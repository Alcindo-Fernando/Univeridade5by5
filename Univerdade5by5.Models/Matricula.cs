
namespace Univerdade5by5.Models
{
    public class Matricula
    {
        public int Ano { get; set; }
        public int Semestre { get; set; }
        public int FkAluno { get; set; }
        public int Id { get; set; }
        public string Status { get; set; }


        public Matricula(int ano, int semestre, int fkAluno)
        {
            this.Ano = ano;
            this.Semestre = semestre;
            this.FkAluno = fkAluno;
        }

        public Matricula(int id,int ano, int semestre, string status, int fkAluno)
        {
            this.Id = id;
            this.Ano = ano;
            this.Semestre = semestre;
            this.FkAluno = fkAluno;
            this.Status = status;
        }

        public Matricula(int id, int ano, int semestre, string status)
        {
            this.Id = id;
            this.Ano = ano;
            this.Semestre = semestre;
            this.Status = status;
        }


        public override string ToString()
        {
            string aluno = this.FkAluno > 0 ? $" {this.FkAluno,-8} |" : "";

            return $"| {this.Id,-6} | {this.Ano,-6} | {this.Semestre,-8} |{aluno} {this.Status,-12} |";
        }

    }
}
