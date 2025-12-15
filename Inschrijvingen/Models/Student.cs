using System.Collections.ObjectModel;

namespace Inschrijvingen.Models
{
    public class Student
    {
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public char Sex { get; set; }
        public List<Olod> Olods { get; }

        public Student()
        {
            this.Olods = new List<Olod>();
        }

        public void SubscribeTo(Olod olod)
        {
            //TODO: validatie

            this.Olods.Add(olod);
        }

        public string GetOlodSummary()
        {
            return string.Join(",", this.Olods.Select(o => o.Name));
        }

        private int GetTotalCredits()
        {
            return this.Olods.Sum(o => o.Credits);
        }

        public override string ToString()
        {
            return $"{this.Name} ({this.Sex})\r\n{this.GetTotalCredits()} studiepunten";
        }
    }
}
