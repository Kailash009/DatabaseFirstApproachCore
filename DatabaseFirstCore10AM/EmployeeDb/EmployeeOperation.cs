using DatabaseFirstCore10AM.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirstCore10AM.EmployeeDb
{
    public class EmployeeOperation
    {
        private readonly EmployeeDbContext _empDb;

        public EmployeeOperation(EmployeeDbContext empDb)
        {
            _empDb = empDb;
        }
        public async Task<List<TblEmployee>> GetEmployees()
        {
            return await _empDb.TblEmployees.ToListAsync();
        }
        public async Task<bool> AddEmployee(TblEmployee empObj)
        {
            _empDb.Add(empObj);
            int n = await _empDb.SaveChangesAsync();
            if (n != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<TblEmployee> GetEmployee(int id)
        {
            return await _empDb.TblEmployees.FirstOrDefaultAsync(m => m.Eid == id);
        }
        public async Task<bool> UpdateEmployee(TblEmployee empObj)
        {
            _empDb.Entry(empObj).State=EntityState.Modified;
            int n = await _empDb.SaveChangesAsync();
            if (n != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<bool> DeleteEmployee(int id)
        {
            var employee=await _empDb.TblEmployees.FirstOrDefaultAsync(m => m.Eid == id);
            if(employee!=null)
            {
                _empDb.TblEmployees.Remove(employee);
                int n = await _empDb.SaveChangesAsync();
                if (n != 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }
    }
}






