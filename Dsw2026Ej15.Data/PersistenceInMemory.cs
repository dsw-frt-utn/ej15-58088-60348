using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Dsw2026Ej15.Domain;

namespace Dsw2026Ej15.Data;

public class PersistenceInMemory : IPersistence
{
    private readonly List<Doctor> _doctors;
    private List<Speciality> _specialities;

    public PersistenceInMemory()
    {
        _doctors = new List<Doctor>();
        _specialities = new List<Speciality>();

        LoadSpecialities().Wait();
    }

   
    private async Task LoadSpecialities()
    {
        try
        {
            
            var json = await File.ReadAllTextAsync("specialities.json");

            var specialities = JsonSerializer.Deserialize<List<Speciality>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (specialities != null)
            {
                _specialities = specialities;
            }
        }
        catch (FileNotFoundException)
        {
         
            _specialities = new List<Speciality>();
        }
    }

    public IEnumerable<Doctor> GetAllDoctors() => _doctors;

    public void AddDoctor(Doctor doctor) => _doctors.Add(doctor);

    public Doctor GetDoctorById(Guid id) => _doctors.FirstOrDefault(d => d.Id == id);

    public IEnumerable<Speciality> GetAllSpecialities() => _specialities;
}

