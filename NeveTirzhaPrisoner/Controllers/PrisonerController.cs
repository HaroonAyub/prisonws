using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NeveTirzhaPrisoner.API.Models;
using NeveTirzhaPrisoner.Core.DTOs;
using NeveTirzhaPrisoner.Core.Services;
using NeveTirzhaPrisoner.Service;
using System;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NeveTirzahPrison.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrisonerController : ControllerBase
    {
        private readonly IPrisonerService _prisonerService;
        private readonly IPrisonerGuardService _prisonerGuardService;
        private readonly IDisciplineReportService _disciplineReportService;
        private readonly IMapper _mapper;

        public PrisonerController(
            IPrisonerService prisonerService,
            IPrisonerGuardService prisonerGuardService,
            IDisciplineReportService disciplineReportService,
            IMapper mapper)
        {
            _prisonerService = prisonerService;
            _prisonerGuardService = prisonerGuardService;
            _disciplineReportService = disciplineReportService;
            _mapper = mapper;
        }

        // GET: api/<PrisonerController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_mapper.Map<IEnumerable<PrisonerDTO>>(_prisonerService.Get()));
        }

        // GET api/<PrisonerController>/5
        [HttpGet("{id}")]
        public ActionResult<PrisonerDTO> Get(int id)
        {
            var prisoner = _prisonerService.GetById(id);
            if (prisoner == null)
                return NotFound();

            return Ok(_mapper.Map<PrisonerDTO>(prisoner));
        }

        // POST api/<PrisonerController>
        [HttpPost]
        public IActionResult Post([FromBody] PrisonerPostModel value)
        {
            var guard = _prisonerGuardService.GetById(value.PrisonGuardId);
            if (guard == null)
                return BadRequest("The selected prison guard does not exist.");

            var prisoner = new Prisoner
            {
                Name = value.Name,
                DateBirth = value.DateBirth,
                YearsInPrison = value.YearsInPrison,
                Religion = value.Religion,
                PrisonGuard = guard
            };

            _prisonerService.Post(prisoner);
            return CreatedAtAction(
                nameof(Get),
                new { id = prisoner.Id },
                _mapper.Map<PrisonerDTO>(prisoner));
        }

        // PUT api/<PrisonerController>/5
        [HttpPut("{id}")]
        public ActionResult<Prisoner> Put(int id, [FromBody] PrisonerPostModel value)
        {
            var guard = _prisonerGuardService.GetById(value.PrisonGuardId);
            if (guard == null)
                return BadRequest("The selected prison guard does not exist.");

            var prisoner = new Prisoner
            {
                Name = value.Name,
                DateBirth = value.DateBirth,
                YearsInPrison = value.YearsInPrison,
                Religion = value.Religion,
                PrisonGuard = guard
            };

            var updatedPrisoner = _prisonerService.Put(id, prisoner);
            return updatedPrisoner == null
                ? NotFound()
                : Ok(_mapper.Map<PrisonerDTO>(updatedPrisoner));
        }

        // DELETE api/<PrisonerController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_prisonerService.GetById(id) == null)
                return NotFound();

            if (_disciplineReportService.GetAll(id).Count > 0)
                return Conflict("This resident has discipline reports and cannot be deleted.");

            _prisonerService.Delete(id);
            return NoContent();
        }
    }
}

