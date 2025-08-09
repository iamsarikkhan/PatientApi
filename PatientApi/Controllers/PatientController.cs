using Microsoft.AspNetCore.Mvc;
using PatientApi.Model;
using PatientApi.Model.Context;
using Microsoft.EntityFrameworkCore;
using PatientApi.Service;

namespace PatientApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientApi : ControllerBase
    {
        private readonly IServicePatient _servicePatient;
        public PatientApi(IServicePatient servicePatient)
        {
            _servicePatient = servicePatient;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPatient()
        {
            var patients = await _servicePatient.GetAllAsync();
            return Ok(patients);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _servicePatient.GetByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }
        [HttpPost]
        public async Task<IActionResult> AddPatient(Patient patient) 
        {
            var Add =  await _servicePatient.AddAsync(patient);
            if (Add == null)
            {
                throw new ArgumentException("Patient Not Found");
            }
            return Ok("Data is Added"); 
        }
        [HttpPut("{id}")] 
        public async Task<IActionResult> UpdatePatient(int id,Patient patient) 
        {
            var Update = await _servicePatient.UpdateAsync(id, patient);
            return Ok("Data is Updated");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var del =await  _servicePatient.DeleteAsync(id);
            return Ok("Data is Deleted");
        }

    }
}
