using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NeveTirzhaPrisoner.API.Models;
using NeveTirzhaPrisoner.Core.DTOs;
using NeveTirzhaPrisoner.Core.Services;
using NeveTirzhaPrisoner.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NeveTirzahPrison.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RehabilitationProgramsController : ControllerBase
    {
        private readonly IRehabilitationProgramsService _rehabilitationProgramsService;
        private readonly IMapper _mapper;
        public RehabilitationProgramsController(IRehabilitationProgramsService rehabilitationPrograms, IMapper mapper)
        {
            _rehabilitationProgramsService = rehabilitationPrograms;
            _mapper = mapper;
        }
        //GET: api/<PrisonerGuardController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_mapper.Map<IEnumerable<RehabilitationProgramsDTO>>(_rehabilitationProgramsService.Get()));
        }

        //GET api/<RehabilitationProgramsController>/5
        [HttpGet("{id}")]
        public ActionResult<RehabilitationProgramsDTO> Get(int id)
        {
            var program = _rehabilitationProgramsService.GetById(id);
            if (program == null)
                return NotFound();

            return Ok(_mapper.Map<RehabilitationProgramsDTO>(program));
        }
        // POST api/<RehabilitationProgramsController>
        [HttpPost]
        public IActionResult Post([FromBody] RehabilitationProgramsPostModel value)
        {
            var program = new RehabilitationPrograms
            {
                Programs = value.Programs,
                Moderator = value.Moderator,
                DayOfWeek = value.DayOfWeek,
                LengthInMonths = value.LengthInMonths,
                MaxNumOfPrisoners = value.MaxNumOfPrisoners,
                CurrentNumOfPrisoners = value.CurrentNumOfPrisoners
            };

            _rehabilitationProgramsService.Post(program);
            return CreatedAtAction(
                nameof(Get),
                new { id = program.Id },
                _mapper.Map<RehabilitationProgramsDTO>(program));
        }

        // PUT api/<RehabilitationProgramsController>/5
        [HttpPut("{id}")]
        public ActionResult<RehabilitationPrograms> Put(int id, [FromBody] RehabilitationProgramsPostModel value)
        {
            var program = new RehabilitationPrograms
            {
                Programs = value.Programs,
                Moderator = value.Moderator,
                DayOfWeek = value.DayOfWeek,
                LengthInMonths = value.LengthInMonths,
                MaxNumOfPrisoners = value.MaxNumOfPrisoners,
                CurrentNumOfPrisoners = value.CurrentNumOfPrisoners
            };

            var updatedProgram = _rehabilitationProgramsService.Put(id, program);
            return updatedProgram == null
                ? NotFound()
                : Ok(_mapper.Map<RehabilitationProgramsDTO>(updatedProgram));
        }
        // DELETE api/<RehabilitationProgramsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_rehabilitationProgramsService.GetById(id) == null)
                return NotFound();

            _rehabilitationProgramsService.Delete(id);
            return NoContent();
        }
    }
}

