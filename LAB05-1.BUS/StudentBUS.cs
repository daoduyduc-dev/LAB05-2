using System.Data;
using LAB05_1.DAL;

namespace LAB05_1.BUS
{
    public class StudentBUS
    {
        private readonly StudentDAL dal = new StudentDAL();

        public DataTable GetAll(bool onlyNoMajor)
        {
            return dal.GetAll(onlyNoMajor);
        }

        public DataTable GetByFaculty(int facultyID, bool onlyNoMajor = false) => dal.GetByFaculty(facultyID, onlyNoMajor);
        public DataTable GetNoMajorByFaculty(int facultyID) => dal.GetNoMajorByFaculty(facultyID);

        public void Add(string id, string name, double avg, int facultyID, int? majorID = null) => dal.Insert(id, name, avg, facultyID, majorID);
        public void Update(string id, string name, double avg, int facultyID, int? majorID = null) => dal.Update(id, name, avg, facultyID, majorID);
        public void Delete(string id) => dal.Delete(id);
        public void RegisterMajor(string sid, int mid) => dal.RegisterMajor(sid, mid);
    }
}
