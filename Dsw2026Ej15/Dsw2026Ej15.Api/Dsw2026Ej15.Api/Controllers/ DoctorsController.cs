using Microsoft.AspNetCore.Mvc;
using Dsw2026Ej15.Data;
using Dsw2026Ej15.Api.Models;    
using Dsw2026Ej15.Api.Exceptions;
using Dsw2026Ej15.Domain;
using System;
using System.Linq;

namespace Dsw2026Ej15.Api.Controllers
{
	[ApiController]
	[Route("api/doctors")]
	public class DoctorsController : ControllerBase
	{
		private readonly IPersistence _persistence;

	
		public DoctorsController(IPersistence persistence)
		{
			_persistence = persistence;
		}

		
		[HttpPost] 
		public IActionResult Post([FromBody] DoctorModel.Request request)
		{
			
			if (string.IsNullOrWhiteSpace(request.Name))
			{
				throw new ValidationException("El nombre del médico es requerido."); 
			}

			if (string.IsNullOrWhiteSpace(request.LicenseNumber))
			{
				throw new ValidationException("El número de licencia es requerido."); 
			}


            var speciality = _persistence.GetAllSpecialities().FirstOrDefault(s => s.Id == request.IdSpeciality);
            if (speciality == null)
			{
				throw new ValidationException("La especialidad indicada no existe.");
			}

			
			var newDoctor = new Doctor
			{
				Name = request.Name,
				LicenseNumber = request.LicenseNumber,
				Speciality = speciality,
				IsActive = true
			};

			_persistence.AddDoctor(newDoctor);

			return Created($"/api/doctors/{newDoctor.Id}", newDoctor);
		}

		[HttpGet] 
		public IActionResult GetAllActive()
		{
			
			var activeDoctors = _persistence.GetAllDoctors()
											.Where(d => d.IsActive)
                                            .Select(d => new DoctorModel.Response(
                                                d.Id,
                                                d.Name,
                                                d.LicenseNumber,
                                                d.Speciality.Name))
                                            .ToList();

			return Ok(activeDoctors);
		}

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var doctor = _persistence.GetDoctorById(id);

            
            if (doctor == null || !doctor.IsActive)
            {
                return NotFound(); 
            }


            var response = new DoctorModel.Response(
                doctor.Id,
                doctor.Name,
                doctor.LicenseNumber,
                doctor.Speciality.Name
            );

            return Ok(response); 
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var doctor = _persistence.GetDoctorById(id);

            
            if (doctor == null || !doctor.IsActive)
            {
                return NotFound(); 
            }

            
            doctor.IsActive = false;

            
            return NoContent(); 
        }
    }
}