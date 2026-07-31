using Dsw2026Ej15.Domain;
using System;
using System.Collections.Generic;

namespace Dsw2026Ej15.Data
{
    public interface IPersistence
    {
       
        IEnumerable<Doctor> GetAllDoctors();
        void AddDoctor(Doctor doctor);
        Doctor GetDoctorById(Guid id);
        IEnumerable<Speciality> GetAllSpecialities();
    }
}