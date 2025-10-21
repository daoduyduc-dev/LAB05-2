using System;
using System.Data;
using System.Data.SqlClient;

namespace LAB05_1.DAL
{
    public class StudentDAL
    {
        public DataTable GetAll(bool onlyNoMajor)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = onlyNoMajor
                    ? @"SELECT S.StudentID, S.FullName, S.AverageScore, F.FacultyName, S.MajorID, M.Name AS MajorName
                FROM Student S
                LEFT JOIN Faculty F ON S.FacultyID = F.FacultyID
                LEFT JOIN Major M ON S.MajorID = M.MajorID
                WHERE S.MajorID IS NULL"
                    : @"SELECT S.StudentID, S.FullName, S.AverageScore, F.FacultyName, S.MajorID, M.Name AS MajorName
                FROM Student S
                LEFT JOIN Faculty F ON S.FacultyID = F.FacultyID
                LEFT JOIN Major M ON S.MajorID = M.MajorID";

                var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public DataTable GetByFaculty(int facultyID, bool onlyNoMajor = false)
        {
            using (var conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT s.StudentID, s.FullName, s.AverageScore, f.FacultyName, m.Name AS MajorName, s.FacultyID, s.MajorID
                               FROM Student s
                               LEFT JOIN Faculty f ON s.FacultyID = f.FacultyID
                               LEFT JOIN Major m ON s.MajorID = m.MajorID
                               WHERE s.FacultyID = @fid";
                if (onlyNoMajor)
                    sql += " AND s.MajorID IS NULL";

                var da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@fid", facultyID);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetNoMajorByFaculty(int facultyID)
        {
            return GetByFaculty(facultyID, true);
        }

        public void Insert(string studentID, string fullName, double avg, int facultyID, int? majorID = null)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Student(StudentID, FullName, AverageScore, FacultyID, MajorID) VALUES(@id,@name,@avg,@fid,@mid)", conn);
                cmd.Parameters.AddWithValue("@id", studentID);
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@avg", avg);
                cmd.Parameters.AddWithValue("@fid", facultyID);
                if (majorID.HasValue)
                    cmd.Parameters.AddWithValue("@mid", majorID.Value);
                else
                    cmd.Parameters.AddWithValue("@mid", DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(string studentID, string fullName, double avg, int facultyID, int? majorID = null)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Student SET FullName=@name, AverageScore=@avg, FacultyID=@fid, MajorID=@mid WHERE StudentID=@id", conn);
                cmd.Parameters.AddWithValue("@id", studentID);
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@avg", avg);
                cmd.Parameters.AddWithValue("@fid", facultyID);
                if (majorID.HasValue)
                    cmd.Parameters.AddWithValue("@mid", majorID.Value);
                else
                    cmd.Parameters.AddWithValue("@mid", DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(string studentID)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Student WHERE StudentID=@id", conn);
                cmd.Parameters.AddWithValue("@id", studentID);
                cmd.ExecuteNonQuery();
            }
        }

        public void RegisterMajor(string studentID, int majorID)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Student SET MajorID=@mid WHERE StudentID=@id", conn);
                cmd.Parameters.AddWithValue("@mid", majorID);
                cmd.Parameters.AddWithValue("@id", studentID);
                cmd.ExecuteNonQuery();
            }
        }


    }
}
