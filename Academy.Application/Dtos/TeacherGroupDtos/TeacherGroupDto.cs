using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Application.Dtos.TeacherGroupDtos
{
    public class TeacherGroupDto
    {
        public int Id { get; set; }
        public string? GroupName { get; set; }
        public string? TeacherName { get; set; }
    }

    public class CreateTeacherGroupDto
    {
        public required int TeacherId { get; set; }
        public required int GroupId { get; set; }
    }

    public class UpdateTeacherGroupDto
    {
        public int Id { get; set; }
        public required int TeacherId { get; set; }
        public required int GroupId { get; set; }
    }
}
