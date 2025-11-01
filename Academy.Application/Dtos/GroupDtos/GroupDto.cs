using Academy.Application.Dtos.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Application.Dtos.GroupDtos
{

    public class GroupDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<StudentDto> Students { get; set; } = [];
        public List<string> TeacherNames { get; set; } = [];
    }

    public class CreateGroupDto
    {
        public required string Name { get; set; }
         public List<int> TeacherIds { get; set; } = [];
    }

    public class UpdateGroupDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
         public List<int> TeacherIds { get; set; } = [];
    }
}
