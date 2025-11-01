using Academy.Application.Dtos.TeacherGroupDtos;
using Academy.Application.Services.Interfaces;
using Academy.Domain.Entities;
using Academy.Domain.Repositories;
using AutoMapper;

namespace Academy.Application.Services.Managers
{
    public class TeacherGroupManager : CrudManager<TeacherGroupDto, CreateTeacherGroupDto, UpdateTeacherGroupDto, TeacherGroup>
, ITeacherGroupService
    {
        private static IMapper mapper;
        private readonly ITeacherGroupRepository _teacherGroupRepository;

        public TeacherGroupManager(IRepositoryAsync<TeacherGroup> repositoryAsync, ITeacherGroupRepository teacherGroupRepository) : base(repositoryAsync, mapper)
        {
            _teacherGroupRepository = teacherGroupRepository;
        }
    }
}
