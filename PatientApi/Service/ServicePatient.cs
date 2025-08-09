using PatientApi.Model;
using PatientApi.Model.Context;
using PatientApi.Repository;

namespace PatientApi.Service
{
    public class ServicePatient : IServicePatient
    {
        private readonly IPatientsRepo _Repo;
        public ServicePatient(IPatientsRepo Repo)
        {
            _Repo = Repo;
        }

        public async Task<List<Patient>> GetAllAsync()

        {
            return await _Repo.GetAllAsync();
        }
        public async Task<Patient> GetByIdAsync(int id)
        {
            return await _Repo.GetByIdAsync(id);
        }
        public async Task<Patient> AddAsync(Patient patient)
        {
            return await _Repo.AddAsync(patient);
        }
        public async Task<Patient> UpdateAsync(int id, Patient patient)
        {
            return await _Repo.UpdateAsync(id, patient);
        }
public async Task<Patient> DeleteAsync(int id)
        {
            return await _Repo.DeleteAsync(id);
        }


    }
}
