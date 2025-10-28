
namespace MelekProject.API.Entities
{
    public class Melek
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}