//IBM - 4DT3SB4\SQLEXPRESS

using System.Data;
using System.Data.SqlClient;

string connectionString = "Server=IBM-4DT3SB4\\SQLEXPRESS;Database=PracticeDb;Trusted_Connection=True;";
string insertQuery = "INSERT INTO Emps(Id,Namee,Salary) values(@id,@namee,@salary)";
string selectQuery = "SELECT * FROM EMPS";
string updateQuery = "UPDATE EMPS SET Salary=@salary where Id=@id";
string deleteQuery = "DELETE FROM EMPS WHERE Id=@id";

try
{
    // connecting db (connected artitecture)
    //using (SqlConnection con = new SqlConnection(connectionString))
    //{
    //    con.Open();
    //    Console.WriteLine("Database is connected");

    //    // sqlCommand with insert query
    //    //using (SqlCommand cmd = new SqlCommand(insertQuery, con))
    //    //{
    //    //    Console.WriteLine("Into the insert command");

    //    //    //cmd.Parameters.AddWithValue("@id", 1);
    //    //    //cmd.Parameters.AddWithValue("@namee", "chinnu");
    //    //    //cmd.Parameters.AddWithValue("@salary", 11000);

    //    //    Console.WriteLine("Enter ID");
    //    //    int enterId = Convert.ToInt32(Console.ReadLine());
    //    //    Console.WriteLine("Enter name");
    //    //    string enterName = Console.ReadLine();
    //    //    Console.WriteLine("Enter salary");
    //    //    int enterSalary = Convert.ToInt32(Console.ReadLine());

    //    //    cmd.Parameters.AddWithValue("@id", enterId);
    //    //    cmd.Parameters.AddWithValue("@namee", enterName);
    //    //    cmd.Parameters.AddWithValue("@salary", enterSalary);

    //    //    int rows = cmd.ExecuteNonQuery();
    //    //    Console.WriteLine($"{rows} rows added newly");
    //    //}


    //    // update query
    //    //using (SqlCommand cmd = new SqlCommand(updateQuery, con))
    //    //{
    //    //    cmd.Parameters.AddWithValue("@salary", 5000);
    //    //    cmd.Parameters.AddWithValue("@ID", 1);
    //    //    int rowsEffected = cmd.ExecuteNonQuery();
    //    //    Console.WriteLine($"Table updated with {rowsEffected} rows");

    //    //    using (SqlCommand cmd2 = new SqlCommand(selectQuery, con))
    //    //    {
    //    //        Console.WriteLine("This is the select query from update");

    //    //        using (SqlDataReader reader = cmd2.ExecuteReader())
    //    //        {
    //    //            Console.WriteLine("----EMPLOYEE TABLE----");
    //    //            while (reader.Read())
    //    //            {
    //    //                Console.WriteLine($"ID : {reader["Id"]}, Name : {reader["Namee"]}, Salary : {reader["Salary"]}");
    //    //            }
    //    //        }
    //    //    }

    //    //}


    //    //read from db
    //    using (SqlCommand cmd = new SqlCommand(selectQuery, con))
    //    {
    //        Console.WriteLine("This is the select query");

    //        using (SqlDataReader reader = cmd.ExecuteReader())
    //        {
    //            Console.WriteLine("----EMPLOYEE TABLE----");
    //            while (reader.Read())
    //            {
    //                //Console.WriteLine($"ID : {reader["Id"]}, Name : {reader["Namee"]}, Salary : {reader["Salary"]}");


    //                int _id = reader.GetInt32(0);
    //                string? _name =  reader.IsDBNull(1) ? null : reader.GetString(1);
    //                decimal _salary = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
    //                Console.WriteLine($"ID : {_id}, Name : {_name}, Salary : {_salary}");
    //            }
    //        }
    //    }

    //    // delete the row from the table
    //    //using(SqlCommand cmd = new SqlCommand(deleteQuery, con))
    //    //{
    //    //    cmd.Parameters.AddWithValue("@id", 2);
    //    //    int rowDeleted = cmd.ExecuteNonQuery();
    //    //    Console.WriteLine($"{rowDeleted} rows deleted from the table");
    //    //}



    //}

    // using disconnected artitet
    //using(SqlConnection con = new SqlConnection(connectionString))
    //{
    //    SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, con);

    //    DataSet ds = new DataSet();

    //    adapter.Fill(ds,"Employ");

    //    DataTable? dt = ds.Tables["Employ"];

    //    SqlCommandBuilder builder = new SqlCommandBuilder(adapter); // auto generate for update delete insert
    //    dt.Rows[0]["Salary"] = 18000;

    //    adapter.Update(ds, "Employ");

    //    foreach (DataRow row in dt.Rows)
    //    {
    //        Console.WriteLine($"Id: {row["Id"]}, Name: {row["Namee"]}, Salary: {row["Salary"]}");
    //    }
    //}

    // SP
    using (SqlConnection con = new SqlConnection(connectionString))
    {
        con.Open();
        using (SqlCommand cmd = new SqlCommand("InsertEmp", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", 2);
            cmd.Parameters.AddWithValue("@Namee", "John Doe");
            cmd.Parameters.AddWithValue("@Salary", 55000);

            int addedrow = cmd.ExecuteNonQuery();
            Console.WriteLine($"{addedrow} row added");
           
        }

    }
   

}
catch(SqlException se)
{
    Console.WriteLine(se.Message);
}
catch (InvalidOperationException oe)
{
    Console.WriteLine(oe.Message);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}