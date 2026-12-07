using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class MemberPlan
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }
    }
}
