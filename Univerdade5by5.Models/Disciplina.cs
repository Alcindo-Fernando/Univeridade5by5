public class Disciplina
    {

    public string Sigla;
    public string Nome { get; set; }
    public string Ementa { get; set; }
    public int cargaHoraria { get; set; }

    public Disciplina(string sigla, string nome, string ementa, int cargaH)
    {
        this.Sigla = sigla;
        this.Nome = nome;
        this.Ementa = ementa;
        this.cargaHoraria = cargaH;
    }

    public override string ToString()
    {
        return $"| {this.Sigla,-8} | {this.Nome,-30} | {this.Ementa,-50} | {this.cargaHoraria,-5} |";
    }

}

