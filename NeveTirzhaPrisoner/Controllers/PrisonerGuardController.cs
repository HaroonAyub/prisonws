using Microsoft.AspNetCore.Mvc;
using NeveTirzhaPrisoner.Core.Services;
using NeveTirzahPrison;
using System;
using AutoMapper;
using NeveTirzhaPrisoner.Core.DTOs;
using NeveTirzhaPrisoner.Service;
using NeveTirzhaPrisoner.API.Models;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NeveTirzahPrison.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrisonerGuardController : ControllerBase
    {
        private readonly IPrisonerGuardService _prisonerGuardService;
        private readonly IMapper _mapper;
        public PrisonerGuardController(IPrisonerGuardService prisonerGuard, IMapper mapper)
        {
            _prisonerGuardService = prisonerGuard;
            _mapper = mapper;
        }
        //GET: api/<PrisonerGuardController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_mapper.Map<IEnumerable<PrisonerGuardDTO>>(_prisonerGuardService.Get()));
        }

        // GET api/<PrisonerGuardController>/5
        [HttpGet("{id}")]
        public ActionResult<PrisonerGuardDTO> Get(int id)
        {
            var prisonGuard = _prisonerGuardService.GetById(id);
            if (prisonGuard == null)
                return NotFound();

            return Ok(_mapper.Map<PrisonerGuardDTO>(prisonGuard));
        }


        // POST api/<PrisonerGuardController>
        [HttpPost]
        public IActionResult Post([FromBody] PrisonerGuardPostModel value)
        {
            var prisonGuard = new PrisonGuard
            {
                Name = value.Name,
                Role = value.Role,
                ShiftTime = value.ShiftTime,
                HourlySalary = value.HourlySalary
            };

            _prisonerGuardService.Post(prisonGuard);
            return CreatedAtAction(
                nameof(Get),
                new { id = prisonGuard.Id },
                _mapper.Map<PrisonerGuardDTO>(prisonGuard));
        }

        // PUT api/<PrisonerGuardController>/5
        [HttpPut("{id}")]
        public ActionResult<PrisonGuard> Put(int id, [FromBody] PrisonerGuardPostModel value)
        {
            var prisonGuard = new PrisonGuard
            {
                Name = value.Name,
                Role = value.Role,
                ShiftTime = value.ShiftTime,
                HourlySalary = value.HourlySalary
            };

            var updatedPrisonGuard = _prisonerGuardService.Put(id, prisonGuard);
            return updatedPrisonGuard == null
                ? NotFound()
                : Ok(_mapper.Map<PrisonerGuardDTO>(updatedPrisonGuard));
        }

        // DELETE api/<PrisonerGuardController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_prisonerGuardService.GetById(id) == null)
                return NotFound();

            _prisonerGuardService.Delete(id);
            return NoContent();
        }

    }
}
