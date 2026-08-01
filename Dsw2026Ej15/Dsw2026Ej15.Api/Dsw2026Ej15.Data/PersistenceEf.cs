using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Dsw2026Ej15.Domain;

namespace Dsw2026Ej15.Data
{
    public class PersistenceEf : IPersistence
    {
        private readonly ApplicationDbContext _context;

        
        public PersistenceEf(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddDoctor(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            _context.SaveChanges(); 
        }

        public IEnumerable<Doctor> GetAllDoctors()
        {
            
            return _context.Doctors.Include(d => d.Speciality).ToList();
        }

        public Doctor GetDoctorById(Guid id)
        {
            return _context.Doctors.Include(d => d.Speciality).FirstOrDefault(d => d.Id == id);
        }

        public IEnumerable<Speciality> GetAllSpecialities()
        {
            return _context.Specialities.ToList();
        }
    }
}