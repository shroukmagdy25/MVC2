using MVC2.Entities.Enums;

namespace MVC2.Entities
{
    public class Trainer: GymUser
    {


        public DateTime HireDate { get; set; }

        public Specialities Specialities { get; set; }

        //Relationship 

        public ICollection<Session> Session { get; set; } = default!;
    }

}
