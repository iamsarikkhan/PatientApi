using PatientApi.Model;

namespace PatientApi.Service
{
    public interface IServicePatient
    {
        Task<List<Patient>> GetAllAsync();
        Task<Patient> GetByIdAsync(int id);
        Task<Patient> AddAsync(Patient patient);
        Task<Patient> UpdateAsync(int id, Patient patient);
        Task<Patient> DeleteAsync(int id);
        
    }
}
