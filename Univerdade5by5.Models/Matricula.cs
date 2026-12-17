
namespace Univerdade5by5.Models
{
    public class Matricula
    {
        public int Ano { get; set; }
        public int Semestre { get; set; }
        public int FkAluno { get; set; }

        public Matricula(int ano, int semestre, int fkAluno)
        {
            this.Ano = ano;
            this.Semestre = semestre;
            this.FkAluno = fkAluno;
        }

    }
}
