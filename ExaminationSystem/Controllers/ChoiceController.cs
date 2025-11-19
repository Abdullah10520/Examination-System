using ExaminationSystem.DTOs.ChoiceDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Response;
using ExaminationSystem.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class ChoiceController : ControllerBase
    {
        ChoiceService _choiceService;
        public ChoiceController(ChoiceService choiceService)
        {
            _choiceService = choiceService;
        }
        [HttpGet]
        public async Task<ApiResponse<object>> GetAll()
        {
            var res = _choiceService.GetAll();

            return new ApiResponse<object> { Data = res, Message = "Get All Choices Successfully", Success = true };
        }
        [HttpGet]
        public async Task<ApiResponse<object>> GetByID(int id)
        {
            var res = await _choiceService.GetByID(id);

            return new ApiResponse<object> { Data = res, Message = "Get Choice Successfully", Success = true };
        }

        [HttpGet]
        public async Task<ApiResponse<object>> GetByQuestion(int questionId)
        {
            var res = await _choiceService.GetByQuestion(questionId);

            return new ApiResponse<object> { Data = res, Message = "Get Choices Per Question Successfully", Success = true };
        }

        [HttpPost]
        public async Task<ApiResponse<object>> Add(AddChoiceDTO ChoiceDTO)
        {
            var res = await _choiceService.Add(ChoiceDTO);

            return new ApiResponse<object> { Data = res, Message = "Added Successfully", Success = true };
        }
        [HttpPut]
        public async Task<ApiResponse<object>>Update(UpdateChoiceDTO ChoiceDTO)
        {
            var res = await _choiceService.Update(ChoiceDTO);
            if (res)
                return new ApiResponse<object> { Data = ChoiceDTO, Message = "Updated Successfully", Success = true };
            return new ApiResponse<object> { Data = null, Message = "Error While updating Successfully", Success = true };
        }
    }
}
