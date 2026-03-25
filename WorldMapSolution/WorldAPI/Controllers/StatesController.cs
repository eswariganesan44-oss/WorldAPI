using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldAPI.DTO.States;
using WorldAPI.Model;

using WorldAPI.Repository;
using WorldAPI.Repository.IRepository;

namespace WorldAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatesController : ControllerBase
    {

        //private readonly ApplicationDbContext _dbContext;

        private readonly IStatesRepository _statesRepository;
        private readonly IMapper _mapper;

        //public CountryController(ApplicationDbContext dbContext, IMapper mapper)
        public StatesController(IStatesRepository statesRepository, IMapper mapper)

        {
            //_dbContext = dbContext;
            _statesRepository = statesRepository;
            _mapper = mapper;
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StatesDto>>> GetAll()
        {
            //var countrie = _dbContext.Countries.ToList();

            var state = await _statesRepository.GetAll();
            //var GetcountryDto = _mapper.Map<GetCountryDto>(countrie);
            var StatesDto = _mapper.Map<List<StatesDto>>(state);

            //if (countrie == null)
            if (state.Count==0)
            {
                return NoContent();
            }
            return Ok(StatesDto);

        }




        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<StatesDto>> GetById(int id)
        {
  
            var states = await _statesRepository.Get(id);

            if (states == null)
            {
                return NoContent();
            }
            var statesDto = _mapper.Map<StatesDto>(states);

            return Ok(statesDto);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreateStatesDto>> Create([FromBody] CreateStatesDto statesDto)
        {
            
            if (_statesRepository.IsRecordExists(x=>x.Name==statesDto.Name))
            {
                return Conflict("State already exists.");
            }

            var state = _mapper.Map<States>(statesDto);

            await _statesRepository.Create(state);

            await _statesRepository.Save();

            return CreatedAtAction(nameof(GetById), new { id = state.Id }, state);
        }



        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStatesDto statesDto)
        {

            if (statesDto == null || id != statesDto.Id)
            {
                return BadRequest();
            }
            var statesFromDb = await _statesRepository.Get(id);
            if (statesFromDb == null)
            {
                return NotFound();
            }

            _mapper.Map(statesDto, statesFromDb);

            await _statesRepository.Update(statesFromDb);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]


        public async Task<IActionResult> DeleteById(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }

            var state = await _statesRepository.Get(id);
            if (state == null)
            {
                return NotFound();
            }
            //_dbContext.Countries.Remove(country);
            //_dbContext.SaveChanges();
            await _statesRepository.Delete(state);
            return NoContent();
        }

    }
}
