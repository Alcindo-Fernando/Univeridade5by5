

namespace Univerdade5by5.Models
{
    public class DisciplinaMatricula
    {


        public int IdDp { get; set; }
        public int Faltas { get; set; }
        public decimal? Nota1 { get; set; }
        public decimal? Nota2 { get; set; }
        public decimal? Sub { get; set; }
        public decimal? Mediafinal { get; set; }
        public string? Situacao { get; set; }

        public string disciplina;
        public int IdMatricula { get; set; }
        

        public DisciplinaMatricula(int idM, string dis)
        {
            this.IdMatricula = idM;
            this.disciplina = dis;
             
        }

        public DisciplinaMatricula()
        {

        }




        public override string ToString()
        {
            return $"| {this.IdDp,-6} | {this.IdMatricula,-9} | {this.disciplina,-20} | {this.Faltas,-6} | {this.Nota1,-5:F1} | {this.Nota2,-5:F1} | {this.Sub,-5:F1} | {this.Mediafinal,-5:F1} | {this.Situacao,-12} |";
        }



    }
}
