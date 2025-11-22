using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Proyecto.Domain
{
    public class LibraryService
    {
        private readonly Dictionary<string, Book> _books = new();
        private readonly Dictionary<string, Student> _students = new();

        private string? _lastTransactionStudentId;
        private string? _lastTransactionBookTitle;
        private bool _inventoryDecremented;

        public LibraryService()
        {
            _books["Clean Code"] = new Book { Title = "Clean Code", Stock = 1 };
            _books["Domain-Driven Design"] = new Book { Title = "Domain-Driven Design", Stock = 0 };
            _books["Patterns of Enterprise"] = new Book { Title = "Patterns of Enterprise", Stock = 2 };

            _students["2023001"] = new Student { StudentId = "2023001", ActiveLoans = 0, HasFines = false, LoanLimit = 3 };
            _students["2023002"] = new Student { StudentId = "2023002", ActiveLoans = 2, HasFines = true, LoanLimit = 3 };
        }

        public bool Login(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password);
        }

        public DecisionResult ValidateAvailabilityAndEligibility(string title, string studentId)
        {
            if (RandomFailure(0.05))
                throw new SystemFailureException("Error de conexión a BD durante validación.");

            if (!_books.ContainsKey(title))
                return DecisionResult.NoStock;

            if (!_students.ContainsKey(studentId))
                return DecisionResult.NotEligible;

            var book = _books[title];
            var student = _students[studentId];

            if (book.Stock <= 0)
                return DecisionResult.NoStock;

            if (student.HasFines || student.ActiveLoans >= student.LoanLimit)
                return DecisionResult.NotEligible;

            return DecisionResult.Success;
        }

        public string RegisterTransactionAndUpdateInventory(string title, string studentId)
        {
            if (RandomFailure(0.08))
                throw new SystemFailureException("Falla de BD al registrar transacción.");

            var book = _books[title];
            var student = _students[studentId];

            book.Stock -= 1;
            student.ActiveLoans += 1;

            _inventoryDecremented = true;
            _lastTransactionBookTitle = title;
            _lastTransactionStudentId = studentId;

            return $"TRX-{DateTime.Now:yyyyMMddHHmmss}";
        }

        public string GenerateDigitalReceipt(string title, string studentId)
        {
            if (RandomFailure(0.05))
                throw new SystemFailureException("Falla al generar comprobante.");

            var sb = new StringBuilder();
            sb.AppendLine("=== Comprobante Digital de Préstamo ===");
            sb.AppendLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Estudiante: {studentId}");
            sb.AppendLine($"Libro: {title}");
            sb.AppendLine($"Observación: Entrega sujeta a políticas de devolución.");
            sb.AppendLine("=======================================");
            return sb.ToString();
        }

        public void Rollback()
        {
            if (_inventoryDecremented && _lastTransactionBookTitle != null && _lastTransactionStudentId != null)
            {
                var book = _books[_lastTransactionBookTitle];
                var student = _students[_lastTransactionStudentId];

                book.Stock += 1;
                student.ActiveLoans = Math.Max(0, student.ActiveLoans - 1);

                _inventoryDecremented = false;
                _lastTransactionBookTitle = null;
                _lastTransactionStudentId = null;
            }
        }

        private bool RandomFailure(double probability)
        {
            var r = new Random(Guid.NewGuid().GetHashCode());
            return r.NextDouble() < probability;
        }
    }
}
