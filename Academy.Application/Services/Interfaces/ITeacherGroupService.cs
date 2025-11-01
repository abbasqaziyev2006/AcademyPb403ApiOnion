using Academy.Application.Dtos.TeacherGroupDtos;
using Academy.Domain.Entities;

namespace Academy.Application.Services.Interfaces;

public interface ITeacherGroupService : ICrudServiceAsync<TeacherGroupDto, CreateTeacherGroupDto, UpdateTeacherGroupDto, TeacherGroup> 
{ }
