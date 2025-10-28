using System;

namespace MelekProject.API.Dtos
{
    public class UpdateMelekDto
    {
        public Guid? Id { get; set; }
        public string? FullName { get; set; }
    }
}