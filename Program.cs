using System;
using DataBase_form_project.Admin;
using DataBase_form_project.User;

namespace DataBase_form_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== LIBRARY MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. User");
                Console.WriteLine("3. Exit");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Admin_UI admin = new Admin_UI();
                    admin.ShowMenu();

                }
                else if (choice == "2")
                {
                    User_Ui user = new User_Ui();
                    user.Start();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Thank you!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }
            }
        }
    }
}
