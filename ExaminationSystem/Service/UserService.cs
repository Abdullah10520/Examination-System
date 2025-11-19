using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.DTOs;
using ExaminationSystem.DTOs.UserDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Service
{
    public class UserService
    {
        UserRepository _userRepository;
        IMapper _mapper;

        public UserService(IMapper mapper)
        {
            _userRepository = new UserRepository();
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetUserDTO>> GetAll()
        {
            return  await _userRepository.GetAll().ProjectTo<GetUserDTO>(_mapper.ConfigurationProvider).ToListAsync();
        }
        public async Task<GetUserDTO> GetById(int id)
        {
            var res = await _userRepository.GetByID(id);
            return _mapper.Map<GetUserDTO>(res);
        }
        public async Task<IEnumerable<GetUserDTO>> GetByRole(UserRole role)
        {
            var res = await _userRepository.GetByRole(role);


            return _mapper.Map<IEnumerable<GetUserDTO>>(res);
        }

        public async Task<bool>Add(AddUserDTO userDTO)
        {
            var User = _mapper.Map<User>(userDTO);
            await _userRepository.Add(User);
            return true;
        }
        public async Task<bool>Delete(int id)
        {
            await _userRepository.Delete(id);
            return true;
        }
        public async Task<bool>Update(UpdateUserDTO userDTO)
        {
            var user = _mapper.Map<User>(userDTO);
            await _userRepository.Update(user);
            return true;
        }
    }
}
