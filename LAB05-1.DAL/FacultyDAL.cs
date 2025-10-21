using System.Data;
using System.Data.SqlClient;

namespace LAB05_1.DAL
{
    public class FacultyDAL
    {
        public DataTable GetAll()
        {
            using (var conn = DBConnection.GetConnection())
            {
                var da = new SqlDataAdapter("SELECT * FROM Faculty", conn);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Insert(string name)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Faculty (FacultyName) VALUES (@name)", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int id, string name)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Faculty SET FacultyName=@name WHERE FacultyID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Faculty WHERE FacultyID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
