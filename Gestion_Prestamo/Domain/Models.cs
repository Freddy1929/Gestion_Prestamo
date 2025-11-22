namespace Gestion_Proyecto.Domain
{
    public enum DecisionResult
    {
        Pending = 0,
        Success = 1,
        NoStock = 2,
        NotEligible = 3
    }

    public class Student
    {
        public string StudentId { get; set; } = string.Empty;
        public int ActiveLoans { get; set; } = 0;
        public bool HasFines { get; set; } = false;
        public int LoanLimit { get; set; } = 3;
    }

    public class Book
    {
        public string Title { get; set; } = string.Empty;
        public int Stock { get; set; } = 0;
    }
}
