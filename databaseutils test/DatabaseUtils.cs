using ADOX;
using System;
using System.Data.OleDb;
using System.IO;

namespace databaseutils_test
{
    public static class DatabaseUtilities
    {
        private const string databaseName = "LibraryDatabase.mdb";
        private const string connectionString = @"Provider=Microsoft Jet 4.0 OLE DB Provider;Data Source = " + databaseName + ";";

        public static void CreateDatabase()
        {
            try
            {
                //check if database does not exist
                if (!File.Exists(databaseName))
                {
                    //create a catalogue object
                    CatalogClass cat = new CatalogClass();

                    //create the database
                    cat.Create(connectionString);
                    Console.WriteLine("Database Created Successfully", "Library Administration System");
                    Console.ReadLine();

                    //create database tables in the database
                    CreateTables();

                    //cleanup
                    cat = null;
                }
                else
                {
                    Console.WriteLine("The database already exists", "Library Administration System");
                    Console.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message, "Library Administration System");
                Console.ReadLine();
            }
        }
        public static bool ExecuteSqlNonQuery(string SQLstring)
        {
            bool success = false;
            try
            {
                OleDbConnection cnn = new OleDbConnection(connectionString);
                cnn.Open();
                OleDbCommand cmd = new OleDbCommand(SQLstring, cnn);
                cmd.ExecuteNonQuery();
                cnn.Close();
                success = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message, "Library Administration System");
                Console.ReadLine();
            }
            return success;
        }

        public static bool ExecuteSQLQuery(string query)
        {
            bool success = false;

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    OleDbCommand cmd = new OleDbCommand(query, con);

                    OleDbDataReader reader = cmd.ExecuteReader();

                    using (reader)
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(reader[0].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return success;
        }

        private static void CreateTables()
        {
            string SQLstring;

            //create book table
            SQLstring = "CREATE TABLE Book("
                + "BookIdNo AUTOINCREMENT NOT NULL,"
                + "Title VARCHAR(50),"
                + "ISBN CHAR(13),"
                + "DeweyNo NUMERIC(6,2),"
                + "PublisherName VARCHAR(50),"
                + "AuthorName VARCHAR(50),"
                + "AuthorInitials VARCHAR(2),"
                + "PRIMARY KEY(BookIdNo)"
                + ")";
            ExecuteSqlNonQuery(SQLstring);

            //create student table
            SQLstring = "CREATE TABLE Student("
                + "StudentIdNo AUTOINCREMENT NOT NULL,"
                + "Surname VARCHAR(50),"
                + "FirstName VARCHAR(50),"
                + "PRIMARY KEY(StudentIdNo)"
                + ")";
            ExecuteSqlNonQuery(SQLstring);

            //create loan table
            SQLstring = "CREATE TABLE Loan("
                + "LoanDate DATE NOT NULL,"
                + "BookIdNo LONG NOT NULL,"
                + "StudentIdNo LONG NOT NULL,"
                + "FOREIGN KEY(BookIdNo) REFERENCES Book(BookIdNo),"
                + "FOREIGN KEY(StudentIdNo) REFERENCES Student(StudentIdNo),"
                + "PRIMARY KEY(BookIdNo, StudentIdNo, LoanDate)"
                + ")";
            ExecuteSqlNonQuery(SQLstring);
        }
    }
}