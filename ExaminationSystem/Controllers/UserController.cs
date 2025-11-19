using System.Threading.Tasks;
using AutoMapper;
using ExaminationSystem.DTOs;
using ExaminationSystem.DTOs.UserDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using ExaminationSystem.Response;
using ExaminationSystem.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        UserRepository _userRepository;
        UserService _userService;
        IMapper mapper;
        public UserController(IMapper _mapper ,UserService userService)
        {
            _userRepository = new UserRepository();
            _userService = userService;
            mapper = _mapper;
        }
        [HttpGet]
        public async Task<ApiResponse<object>> GetAll()
        {
            var res = await _userService.GetAll();
            return new ApiResponse<object> { Success = true,Message="Ok", Data = res };
        }
        [HttpGet]
        public async Task<ApiResponse<object>>GetByRole(UserRole role)
        {
            var res = await _userService.GetByRole(role);
            return new ApiResponse<object> { Success = true, Message = "Success", Data = res };
        }
        [HttpGet]
        public async Task<ApiResponse<object>> GetById(int id)
        {
            var res = await _userService.GetById(id);
            if(res == null)
                return new ApiResponse<object> { Success = false, Message = "Error" };
            return new ApiResponse<object> { Success = true, Message = "Ok", Data = res };
        }
        [HttpPost]
        public async Task<ApiResponse<object>> Add(AddUserDTO userDTO)
        {
            var res = await _userService.Add(userDTO);
            if(res == true)
                return new ApiResponse<object> { Success = true, Message = "Added Successfully" };
            return new ApiResponse<object> { Success = false, Message = "Error When Adding" };

        }
        [HttpPut]
        public async Task<ApiResponse<object>>Update(UpdateUserDTO userDTO)
        {
            var res = await _userService.Update(userDTO);
            if (res == true)
                return new ApiResponse<object> { Success = true, Message = "Updated Successfully" };
            return new ApiResponse<object> { Success = false, Message = "Error When Updateing" };
        }
        [HttpDelete]
        public async Task<ApiResponse<object>> Delete(int id)
        {
            var res = await _userService.Delete(id);
            if (res == true)
                return new ApiResponse<object> { Success = true, Message = "Deleted Successfully" };
            return new ApiResponse<object> { Success = false, Message = "Error While Deleteing" };
        }



    }
}
