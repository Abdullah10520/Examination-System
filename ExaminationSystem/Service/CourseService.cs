using System.Collections.Generic;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.DTOs.CourseDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Service
{
    public class CourseService
    {
        CourseRepository _courseRepository;
        IMapper _mapper;
        public CourseService(CourseRepository courseRepository , IMapper mapper) 
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }
        public async Task<bool>Add(CourseAddDTO courseDTO)
        {
            var res = _mapper.Map<Course>(courseDTO);
            await _courseRepository.Add(res);

            return true;
        }
        public async Task<IEnumerable<CourseGetAllDTO>> GetAll()
        {
            var res = await _courseRepository.GetAll();

            return await res.ProjectTo<CourseGetAllDTO>(_mapper.ConfigurationProvider).ToListAsync();
        }
    }
}
