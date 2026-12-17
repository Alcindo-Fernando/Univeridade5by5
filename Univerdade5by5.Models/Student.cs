namespace Univerdade5by5.Models
{
    public class Student
    {
        public int RA { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();

        public Student(int ra, string name, string cpf)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
        }

        public Student()
        {
        }

        public Student(int ra, string name, string cpf, List<Phone> phones)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
            Phones = phones;
        }

        public Phone phone = new Phone();
        

        public Student(int ra, string name, string cpf, long number, string type)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
            phone.Type = type;
            phone.Number = number;
            Phones.Add(phone);
        }

        public override string ToString()
        {
            return $"| {RA,-8} | {Name,-30} | {CPF,-14} | {phone,-28} |";
        }
    }
}
