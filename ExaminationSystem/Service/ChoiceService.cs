using AutoMapper;
using ExaminationSystem.DTOs.ChoiceDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Service
{
    public class ChoiceService
    {
        ChoiceRepository _choiceRepository;
        IMapper _mapper;
        public ChoiceService(ChoiceRepository choiceRepository ,IMapper mapper)
        {
            _choiceRepository = choiceRepository;
            _mapper = mapper;
        }
        public IEnumerable<GetAllChoicesDTO> GetAll()
        {
            var res = _choiceRepository.GetAll();
            var ReturnedDTO = _mapper.Map<IEnumerable<GetAllChoicesDTO>>(res);
            return ReturnedDTO ;
        }
        public async Task<GetAllChoicesDTO> GetByID(int id)
        {
            var res = await _choiceRepository.GetByID(id);
            var ReturnedDTO = _mapper.Map<GetAllChoicesDTO>(res);
            return ReturnedDTO;
        }
        public async Task<IEnumerable<GetAllChoicesDTO>> GetByQuestion(int Qid)
        {
            var res = await _choiceRepository.GetByQuestion(Qid);
            var ReturnedDTO = _mapper.Map<IEnumerable<GetAllChoicesDTO>>(res);
            return ReturnedDTO;
        }
        public async Task<bool> Add(AddChoiceDTO choiceDTO)
        {
            var choice = _mapper.Map<Choice>(choiceDTO);
            await _choiceRepository.Add(choice);
            return true;
        }

        public async Task<bool> Update(UpdateChoiceDTO choiceDTO)
        {
            var choice = _mapper.Map<Choice>(choiceDTO);
            await _choiceRepository.Update(choice);
            return true;
        }

    }
}
