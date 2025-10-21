using System.Data;
using System.Data.SqlClient;

namespace LAB05_1.DAL
{
    public class MajorDAL
    {
        public DataTable GetByFaculty(int facultyID)
        {
            using (var conn = DBConnection.GetConnection())
            {
                var da = new SqlDataAdapter("SELECT * FROM Major WHERE FacultyID=@fid", conn);
                da.SelectCommand.Parameters.AddWithValue("@fid", facultyID);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Insert(string name, int facultyID)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Major (Name, FacultyID) VALUES (@name,@fid)", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@fid", facultyID);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int majorID, string name, int facultyID)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Major SET Name = @name, FacultyID = @fid WHERE MajorID = @id", conn);
                cmd.Parameters.AddWithValue("@id", majorID);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@fid", facultyID);
                cmd.ExecuteNonQuery();
            }
        }


        public void Delete(int id)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Major WHERE MajorID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
