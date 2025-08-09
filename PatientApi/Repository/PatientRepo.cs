using Microsoft.EntityFrameworkCore;
using PatientApi.Model;
using PatientApi.Model.Context;

namespace PatientApi.Repository
{
    public class PatientRepo : IPatientsRepo
    {
        private readonly ApplicationDbContext _context;
        public PatientRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Patient>> GetAllAsync()
        {
            return await _context.Patients.ToListAsync();
        }
        public async Task<Patient> GetByIdAsync(int id)
        {
            return await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<Patient> AddAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }
        public async Task<Patient> UpdateAsync(int id, Patient patient)
        {
            var exist = await _context.Patients.FirstOrDefaultAsync(u => u.Id == id);
            if (exist == null)
            {
                throw new ArgumentException("Patient Not Found");
            }
            exist.Name = patient.Name;
            exist.Age = patient.Age;
            exist.Disease = patient.Disease;
        await    _context.SaveChangesAsync();
            return exist;


        }
        public async Task<Patient> DeleteAsync(int id)
        {
            var del = await _context.Patients.FindAsync(id);
            _context.Patients.Remove(del);
            await _context.SaveChangesAsync();
            return del;
        }

    }


}

              