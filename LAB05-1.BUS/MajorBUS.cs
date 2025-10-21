using System.Data;
using LAB05_1.DAL;

namespace LAB05_1.BUS
{
    public class MajorBUS
    {
        private readonly MajorDAL dal = new MajorDAL();

        public DataTable GetByFaculty(int facultyID) => dal.GetByFaculty(facultyID);
        public void Insert(string name, int facultyID) => dal.Insert(name, facultyID);
        public void Update(int majorID, string name, int facultyID)
        {
            dal.Update(majorID, name, facultyID);
        }

        public void Delete(int id) => dal.Delete(id);
    }
}
