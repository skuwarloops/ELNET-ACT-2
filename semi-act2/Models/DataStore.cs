namespace AppWithValidation.Models
{
    public static class DataStore
    {
        public static List<string> Courses { get; } = new()
        {
            "Computer Science", "Information Technology", "Business Administration",
            "Accountancy", "Nursing", "Engineering", "Education", "Other"
        };

        public static List<UserModel> Users { get; } = new()
        {
            new UserModel { Id = 1, Name = "Alice Reyes", Email = "alice@example.com", Age = 28, Course = "Computer Science", Password = "hashed", ConfirmPassword = "hashed", CreatedAt = DateTime.Now.AddDays(-10) },
            new UserModel { Id = 2, Name = "Bob Santos", Email = "bob@example.com", Age = 35, Course = "Business Administration", Password = "hashed", ConfirmPassword = "hashed", CreatedAt = DateTime.Now.AddDays(-5) },
        };

        public static List<TransactionModel> Transactions { get; } = new()
        {
            new TransactionModel { Id = 1, Description = "Product Order #001", Amount = 1500.00m, Category = "Order", Date = DateTime.Today.AddDays(-3) },
            new TransactionModel { Id = 2, Description = "Training Enrollment", Amount = 3500.00m, Category = "Enrollment", Date = DateTime.Today.AddDays(-1) },
            new TransactionModel { Id = 3, Description = "Conference Booking", Amount = 800.00m, Category = "Booking", Date = DateTime.Today },
        };

        private static int _nextUserId = 3;
        private static int _nextTxnId = 4;

        public static int NextUserId() => _nextUserId++;
        public static int NextTxnId() => _nextTxnId++;
    }
}
