using System;

namespace Model
{
    public class GuestModel
    {
        public int GuestId { get; set; }
        public string GuestCode { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MI { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string? Address { get; set; }
        public string Email { get; set; } = string.Empty;
        public string IDType { get; set; } = string.Empty;
        public string IDNum { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string GuestStatus { get; set; } = "Active";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string DisplayFullName =>
            string.IsNullOrWhiteSpace(FullName)
                ? (string.IsNullOrWhiteSpace(MI) ? $"{FirstName} {LastName}".Trim() : $"{FirstName} {MI}. {LastName}".Trim())
                : FullName;

        public static int ComputeAge(DateTime dateOfBirth)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }
    }
}
