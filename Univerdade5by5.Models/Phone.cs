namespace Univerdade5by5.Models
{
    public class Phone
    {
        public long Number { get; set; }
        public string Type { get; set; }

       public Phone (long number, string type)
        {
            this.Number = number;
            this.Type = type;
        }

        public Phone()
        {

        }


        public override string ToString()
        {
            return $"{this.Number,-15} | {this.Type,-10}";
        }

    }
}