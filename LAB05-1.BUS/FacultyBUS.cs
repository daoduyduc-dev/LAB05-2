using System.Data;
using LAB05_1.DAL;

namespace LAB05_1.BUS
{
    public class FacultyBUS
    {
        private readonly FacultyDAL dal = new FacultyDAL();

        public DataTable GetAll() => dal.GetAll();
        public void Insert(string name) => dal.Insert(name);
        public void Update(int id, string name) => dal.Update(id, name);
        public void Delete(int id) => dal.Delete(id);
    }
}
