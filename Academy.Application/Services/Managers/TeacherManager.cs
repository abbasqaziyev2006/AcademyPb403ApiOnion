using Academy.Application.Dtos.GroupDtos;
using Academy.Application.Services.Interfaces;
using Academy.Domain.Entities;
using Academy.Domain.Repositories;
using AutoMapper;

namespace Academy.Application.Services.Managers
{
    public class TeacherManager
      : CrudManager<TeacherDto, CreateTeacherDto, UpdateTeacherDto, Teacher>, ITeacherService
    {
        private static IMapper mapper;
        private readonly ITeacherRepository _teacherRepository;

        public TeacherManager(IRepositoryAsync<Teacher> repositoryAsync, ITeacherRepository teacherRepository
        ) : base(repositoryAsync, mapper)
        {
            _teacherRepository = teacherRepository;
        }
    }
}