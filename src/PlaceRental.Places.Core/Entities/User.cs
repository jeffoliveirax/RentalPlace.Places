namespace PlaceRental.Places.Core.Entities
{
    public class User : BaseEntity
    {
        protected User() { }
        public User(int id, string fullName, string email)
            : base()
        {
            Id = id;
            FullName = fullName;
            Email = email;
        }

        public string FullName { get; private set; }
        public string Email { get; private set; }
    }
}