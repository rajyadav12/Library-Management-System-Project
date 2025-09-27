namespace Library_Management_System.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }

        public ICollection<BorrowRecord> BorrowRecords { get; set; }
    }
}
