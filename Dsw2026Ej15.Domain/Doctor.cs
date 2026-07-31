namespace Dsw2026Ej15.Domain;

public class Doctor : BaseEntity
{
    public string Name { get; set; } 
    public string LicenseNumber { get; set; } 
    public bool IsActive { get; set; } = true;
    public Speciality Speciality { get; set; }
    

}
