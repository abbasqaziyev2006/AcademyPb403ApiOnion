using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Application.Dtos.GroupDtos
{
    public class TeacherDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<string> GroupNames { get; set; } = [];
    }

    public class CreateTeacherDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
    }

    public class UpdateTeacherDto
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
    }
}
