using System.Numerics;

namespace GymMangmentSystem.Entities
{
    public class Member : GymUser 
    {
        public string? photo { get; set; }
        public ICollection<MemberShip> Plans { get; set; }
    }
}
