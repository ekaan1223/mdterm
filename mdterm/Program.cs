using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace mdterm
{
    internal class Program
    {   //bu başlangıç kısmını ilk başta class ekleyerek 4-5 kez yapmaya çalıştım ama başarısız olduğum için gpt den yardım aldım
        static string[] stops = { "A", "B", "C", "D", "E" };
        static int currentStop = 0;
        static int day = 1;
        static int money = 100;
        static int energy = 5;
        static Random rng = new Random();
        static bool isRunning = true;
        //bu kısım
        static void Main(string[] args)
        {
            Console.WriteLine("============================");
            Console.WriteLine("=Welcome to the placeholder=");
            Console.WriteLine("============================");

            while (isRunning)
            {
                if (day > 30)
                {
                    Console.WriteLine("30 days have passed you lost");
                    break;
                }
                if (energy <= 0)
                {
                    Console.WriteLine("Your energy has dropped to 0 you lost");
                    break;
                }

                if (money <= 0)
                {
                    Console.WriteLine("You lost money went negative");
                    break;
                }
                

                if (currentStop == stops.Length - 1)
                {
                    Console.WriteLine("you won");
                    break; 
                }


                //her tur bunları göstericek
                Console.WriteLine("========================");
                Console.WriteLine("|Day: " + day);
                Console.WriteLine("|stop: " + stops[currentStop]);
                Console.WriteLine("|Energy: " + energy + "/5");
                Console.WriteLine("|Money: " + money);
                Console.WriteLine("========================");

                //menü
                Console.WriteLine("1-Go to the next stop (-15 dollars , -1 energy , +1 day");
                Console.WriteLine("2-Work (+20 dollars , -1 energy , +1 day");
                Console.WriteLine("3-Rest (+2 energy , +1 day");
                Console.WriteLine("4-Status");
                Console.WriteLine("5-Help");
                Console.WriteLine("6-shop");
                Console.WriteLine("7-Quit game");

                Console.WriteLine("your choice is: ");
                string choice = Console.ReadLine();

                //kararlar sadece if ile yazdım
                if (choice == "1") ;
                {
                    travel();
                }

                else if (choice == "2")
                {
                    work();
                }

                else if (choice == "3")
                {
                    rest();
                }
                else if (choice == "4")
                {
                    showStatus();
                }


                else if (choice == "5")
                {
                    showHelp();
                }
                else if (choice == "6")
                {
                    shop();
                }

                else if (choice == "7")
                {
                    Console.WriteLine("ByeBye");
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("Invalid input please choose an input that is between or is 1-7");
                }


            }
        }
        
        static void travel()
        {
            if (currentStop == stops.Length - 1)
            {
                Console.WriteLine("You are already at the final stop");
                return;
            }
            if (money < 15)
            {
                Console.WriteLine("you are broke go work");
                return ;
            }
            if (energy < 1)
            {
                Console.WriteLine("you have no energy");
                return ;
            }
        }

    }
}
