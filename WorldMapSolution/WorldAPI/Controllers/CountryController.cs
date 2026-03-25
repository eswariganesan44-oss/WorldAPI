using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorldAPI.Data;
using WorldAPI.DTO.Country;
using WorldAPI.DTO.States;
using WorldAPI.Model;
using WorldAPI.Repository.IRepository;

namespace WorldAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        //private readonly ApplicationDbContext _dbContext;

        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CountryController> _logger;

        //public CountryController(ApplicationDbContext dbContext, IMapper mapper)
        public CountryController(ICountryRepository countryRepository, IMapper mapper, ILogger<CountryController> logger)

        {
            //_dbContext = dbContext;
            _countryRepository = countryRepository;
            _mapper = mapper;
            _logger = logger;
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetCountryDto>>> GetAll()
        {
            //var countrie = _dbContext.Countries.ToList();

            var countrie = await _countryRepository.GetAll(); 
           
            //if (countrie == null)
            if (!countrie.Any())
            {
                return NoContent();
            }

            //var GetcountryDto = _mapper.Map<GetCountryDto>(countrie);
            var GetCountryDto = _mapper.Map<List<GetCountryDto>>(countrie);


            return Ok(GetCountryDto);

        }




        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<GetCountryDto>> GetById(int id)
        {
            //var country = _dbContext.Countries.Find(id);

            var country = await _countryRepository.Get(id);

            if (country == null)
            {
                _logger.LogError($"Error while try to get record id: {id}");


                return NoContent();
            }
            var countryDto = _mapper.Map<GetCountryDto>(country);

            return Ok(countryDto);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreateCountryDto>> Create([FromBody]CreateCountryDto countryDto)
        {
           
            if (_countryRepository.IsRecordExists(c => c.Name==countryDto.Name))
            {
                return Conflict("Country already exists.");
            }

          
            var country = _mapper.Map<Country>(countryDto);

           await _countryRepository.Create(country);

            await _countryRepository.Save();

            return CreatedAtAction(nameof(GetById), new {id = country.Id}, country);
        }

       

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCountryDto countryDto)
        {

            if (countryDto==null || id != countryDto.Id)
            {
                return BadRequest();
            }
            var countryFromDb = await _countryRepository.Get(id);
            if (countryFromDb == null)
            {
                return NotFound();
            }

            _mapper.Map(countryDto, countryFromDb);

            await _countryRepository.Update(countryFromDb);
            return NoContent();
        }
       
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        public async Task<IActionResult> DeleteById(int id)
        {
            if(id==0)
            {
                return BadRequest();
            }

            var country = await _countryRepository.Get(id);
            if (country == null)
            {
                return NotFound();
            }
            //_dbContext.Countries.Remove(country);
            //_dbContext.SaveChanges();
            await _countryRepository.Delete(country);
            return NoContent();
        } 


    }

    
}
