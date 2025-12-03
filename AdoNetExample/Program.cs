using Microsoft.Data.SqlClient;

namespace AdoNetExample
{
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //windows authentication
                string connectionString = "Server=localhost\\SQLEXPRESS; Database=StudentDb; Trusted_Connection=True; TrustServerCertificate=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    //sql command to create a table students
                    string createTableQuery = @"
                    create table Students
                        (StudentId int primary key identity(1,1),
                         FirstName varchar(50),
                         LastName varchar(50),
                         Age int);";

                    using (SqlCommand cmd = new SqlCommand(createTableQuery, connection))
                    {
                        cmd.ExecuteNonQuery(); // normally use for create,update,insert,delete without returning rows
                        Console.WriteLine("Table Students created succesfully ");
                    }



                    //INSERTING DATA

                    //example data to insert
                    string studentFirstName = "Shemeel";
                    string studentSecondName = "Sakeer";
                    int studentAge = 21;

                    //parameterized insert statement to prevent sql injection
                    string insertsql = @"
                        insert into Students(FirstName,LastName,Age) 
                        values (@FirstName,@LastName,@Age);";

                    using (SqlCommand command = new SqlCommand(insertsql, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@FirstName", studentFirstName);
                        command.Parameters.AddWithValue("@LastName", studentSecondName);
                        command.Parameters.AddWithValue("@Age", studentAge);

                        command.ExecuteNonQuery();
                    }

                    //UPDATE STUDENT

                    int id = 1;
                    string newfirstname = "Nirooz";
                    string newsecondname = "Rahees";
                    int newage = 23;

                    string updatedsql = @"
                        update Students
                        set FirstName=@FirstName,
                            LastName=@SecondName,
                            Age=@Age
                        where StudentId=@StudentId;";

                    using (SqlCommand cmd = new SqlCommand(updatedsql, connection))
                    {
                        cmd.Parameters.AddWithValue("FirstName", newfirstname);
                        cmd.Parameters.AddWithValue("SecondName", newsecondname);
                        cmd.Parameters.AddWithValue("Age", newage);
                        cmd.Parameters.AddWithValue("StudentId", id);

                        cmd.ExecuteNonQuery();
                        Console.WriteLine("executed successfully");
                    }


                    //VIEW ALL STUDENT
                    string viewtable = @"
                    select * from Students;";

                    using (SqlCommand cmd = new SqlCommand(viewtable, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(
                                $"ID: {reader["StudentId"]}," +
                                $"Name:{reader["FirstName"]} {reader["LastName"]}," +
                                $"Age:{reader["Age"]}"
                                );
                        }
                    }

                    //delete a student
                    string deletestdnt = "delete from Students";

                    using (SqlCommand cmd=new SqlCommand(deletestdnt, connection))
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Deleted succesfully");
                    }
                      
                        //connection.Close();
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

