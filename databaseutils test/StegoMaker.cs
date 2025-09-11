using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace databaseutils_test
{
    internal class DatabaseTest
    {
        /*
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Library System Application\n\nChoose an option from the menu:\n");
            MainMenu();
        }
        */

        static void MainMenu()
        {
            char choice = '0';
            while (true)
            {
                Console.WriteLine("MAIN MENU\n\na) Admin Only\n1) Add Student\n2) Add Book\nq) Quit\n");
                try
                {
                    choice = Char.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 'a':
                            AdminMenu();
                            break;
                        case '1':
                            AddStudent();
                            break;
                        case '2':
                            AddBook();
                            break;
                        case '3':
                            MakeQuery();
                            break;
                        case 'q':
                            System.Environment.Exit(0);
                            break;
                        default:
                            throw new Exception();
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Try again.");
                }
            }
        }
        static void AddData(string SQLstring)
        {
            //run the command
            bool success = DatabaseUtilities.ExecuteSqlNonQuery(SQLstring);
            if (!success)
            {
                Console.WriteLine("Data entry unsuccessful");
            }
            else Console.WriteLine("Data successfully added");
            Console.ReadLine();
        }

        static void AddStudent()
        {
            string sForename;
            string sSurname;
            Console.WriteLine("Enter student forename:");
            sForename = Console.ReadLine();
            Console.WriteLine("Enter student surname:");
            sSurname = Console.ReadLine();

            //insert a row into the student table
            string SQLstring = "INSERT INTO Student(FirstName, Surname) " + "Values( '" + sForename + "', '" + sSurname + "')";
            AddData(SQLstring);
        }

        static void MakeQuery()
        {
            DatabaseUtilities.ExecuteSQLQuery("SELECT Surname FROM Student;");
        }

        static void AddBook()
        {
            string title;
            string ISBN;
            string DeweyNo;
            string pubName;
            string authname;
            string authinit;
            Console.WriteLine("Enter book title:");
            title = Console.ReadLine();
            Console.WriteLine("Enter its ISBN:");
            ISBN = Console.ReadLine();
            Console.WriteLine("Enter its Dewey Number:");
            DeweyNo = Console.ReadLine();
            Console.WriteLine("Enter the name of the publisher");
            pubName = Console.ReadLine();
            Console.WriteLine("Enter the name of the author:");
            authname = Console.ReadLine();
            Console.WriteLine("Enter the author's initials:");
            authinit = Console.ReadLine();

            //insert a row into the book table
            string SQLstring = "INSERT INTO Book(Title, ISBN, DeweyNo, PublisherName, AuthorName, AuthorInitials) "
                + "Values( '"
                + title + "', '"
                + ISBN + "', '"
                + DeweyNo + "', '"
                + pubName + "', '"
                + authname + "', '"
                + authinit + "')";

            AddData(SQLstring);
        }
        static void AdminMenu()
        {
            char choice = '0';
            bool valid = false;
            while (!valid)
            {

                Console.WriteLine("ADMIN MENU\n\n1) Create Database\n2) Backup Database\n");
                try
                {
                    choice = Char.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case '1':
                            DatabaseUtilities.CreateDatabase();
                            valid = true;
                            break;
                        case '2':
                            valid = true;
                            break;
                        default: throw new Exception();
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Try again.");
                }
            }
        }
    }
}
