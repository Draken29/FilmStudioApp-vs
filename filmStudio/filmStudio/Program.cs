using System;
using System.Collections.Generic;

namespace filmStudio
{
    class film
    {
        public string[] Title { get; set; }
        public string want { get; set; }
        public string title { get; set; }
        public int cost { get; set; }
        public int v { get; set; }

        public string ticket { get; set; }
        public string all { get; set; }
        public int day { get; set; }

        public List<string> bookedFilms = new List<string>();
        public List<int> bookedDays = new List<int>();
        public int totalCost = 0;

        public void whatdoyouwant()
        {
            
            while (true)
            {
                Console.WriteLine("so what do you want single or family offer?");
                want = Console.ReadLine();
                if (want == null) want = "";
                string wl = want.Trim().ToLower();
                if (wl == "single" || wl == "family" || wl == "family offer")
                {
                    if (wl == "family offer") want = "family";
                    break;
                }
                Console.WriteLine("try again please (type 'single' or 'family')");
            }

            if (want == "single")
            {
                while (true)
                {
                    Console.WriteLine("what film you want?");
                    title = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(title))
                    {
                        Console.WriteLine("try again");
                        continue;
                    }
                    string norm = title.Trim().Replace("?", "").ToLower();

                    if (norm == "star worse" || norm == "dwan of yona" || norm == "once upon time" || norm == "it" || norm == "why me")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("try again (enter a valid film from the list)");
                    }
                }
                while (true)
                {
                    Console.WriteLine("");
                    Console.WriteLine("how many tickets you want to buy?");
                    string costInput = Console.ReadLine();
                    if (int.TryParse(costInput, out int parsedCost) && parsedCost > 0)
                    {
                        cost = parsedCost;
                        break;
                    }
                    Console.WriteLine("Invalid number. try again (enter a positive integer).");
                }
                while (true)
                {
                    Console.WriteLine("");
                    Console.WriteLine("which day you want to come? (only this week You can make a reservation)");
                    string dayInput = Console.ReadLine();
                    if (int.TryParse(dayInput, out int parsedDay) && parsedDay > 0)
                    {
                        day = parsedDay;
                        break;
                    }
                    Console.WriteLine("Invalid day. try again (enter a number).");
                }
                string normTitle = title.Trim().Replace("?", "").ToLower();
                if (normTitle == "star worse")
                {
                    Console.WriteLine("the time of it is to normal2 room in 10am and vip1 room is in 8am");
                    Console.WriteLine("");
                    while (true)
                    {
                        Console.WriteLine("so do you want to be vip or normal room?");
                        ticket = Console.ReadLine();
                        if (ticket == null) ticket = "";
                        string tl = ticket.Trim().ToLower();
                        if (tl == "normal")
                        {
                            v = cost * 10;
                            Console.WriteLine("The booking is Star Worse to " + cost + " person the cost it " + v + " in 10am normal2 room " + " and the day is " + day + " don't forget ");
                            break;
                        }
                        else if (tl == "vip")
                        {
                            v = cost * 15;
                            Console.WriteLine("The booking is Star Worse to " + cost + " person the cost it " + v + " in 8am vip1 room " + "and the day is " + day + " don't forget ");
                            break;
                        }
                        Console.WriteLine("try again (type 'normal' or 'vip')");
                    }
                }
                else if (normTitle == "dwan of yona")
                {
                    Console.WriteLine("the time of it is to normal1 room in 10am and the vip2 room 12am");
                    Console.WriteLine("");
                    while (true)
                    {
                        Console.WriteLine("so do you want to be vip or normal room?");
                        ticket = Console.ReadLine();
                        if (ticket == null) ticket = "";
                        string tl = ticket.Trim().ToLower();
                        if (tl == "normal")
                        {
                            v = cost * 6;
                            Console.WriteLine("The booking is Dwan of Yona to " + cost + " person " + "the cost it " + v + " in 10am normal1 room" + " and the day is " + day + " don't forget ");
                            break;
                        }
                        else if (tl == "vip")
                        {
                            v = cost * 8;
                            Console.WriteLine("The booking is Dwan of Yona to " + cost + " person " + "the cost it " + v + " in 12am vip2 room" + " and the day is " + day + " don't forget ");
                            break;
                        }
                        Console.WriteLine("try again (type 'normal' or 'vip')");
                    }
                }
                else if (normTitle == "once upon time")
                {
                    Console.WriteLine("the time of it is to normal4 room in 2pm and the vip3 room 12m");
                    Console.WriteLine("");
                    while (true)
                    {
                        Console.WriteLine("so do you want to be vip or normal room?");
                        ticket = Console.ReadLine();
                        if (ticket == null) ticket = "";
                        string tl = ticket.Trim().ToLower();
                        if (tl == "normal")
                        {
                            v = cost * 15;
                            Console.WriteLine("The booking is Once Upon Time to " + cost + " person " + "the cost it " + v + " in 2pm normal4 room" + " and the day is " + day + " don't forget ");
                            break;
                        }
                        else if (tl == "vip")
                        {
                            v = cost * 20;
                            Console.WriteLine("The booking is Once Upon Time to " + cost + " person " + "the cost it " + v + " in 12am vip3 room" + " and the day is " + day + " don't forget ");
                            break;
                        }
                        Console.WriteLine("try again (type 'normal' or 'vip')");
                    }
                }
                else if (normTitle == "it")
                {
                    Console.WriteLine("the time of it is to normal3 room in 2pm and vip4 room 4pm");
                    Console.WriteLine("");
                    while (true)
                    {
                        Console.WriteLine("so do you want to be vip or normal room?");
                        ticket = Console.ReadLine();
                        if (ticket == null) ticket = "";
                        string tl = ticket.Trim().ToLower();
                        if (tl == "normal")
                        {
                            v = cost * 11;
                            Console.WriteLine("The booking is It to " + cost + " person " + "the cost it " + v + " in 2pm normal3 room" + " and the day is " + day + " don't forget");
                            break;
                        }
                        else if (tl == "vip")
                        {
                            v = cost * 13;
                            Console.WriteLine("The booking is It to " + cost + " person " + "the cost it " + v + " in 4pm vip4 room " + " and the day is " + day + " don't forget ");
                            break;
                        }
                        Console.WriteLine("try again (type 'normal' or 'vip')");
                    }
                }
                else if (normTitle == "why me")
                {
                    Console.WriteLine("the time of it is to normal5 room in 6pm and vip6 room 4pm");
                    Console.WriteLine("");
                    while (true)
                    {
                        Console.WriteLine("so do you want to be vip or normal room?");
                        ticket = Console.ReadLine();
                        if (ticket == null) ticket = "";
                        string tl = ticket.Trim().ToLower();
                        if (tl == "normal")
                        {
                            v = cost * 10;
                            Console.WriteLine("The booking is Why me? to " + cost + " person " + "the cost it " + v + " in 6pm normal5 room " + " and the day is " + day + " don't forget ");
                            break;
                        }
                        else if (tl == "vip")
                        {
                            v = cost * 15;
                            Console.WriteLine("The booking is Why me? to " + cost + " person " + "the cost it " + v + " in 4pm vip6 room" + " and the day is " + day + " don't forget ");
                            break;
                        }
                        Console.WriteLine("try again (type 'normal' or 'vip')");
                    }
                }

                bookedFilms.Add(title);
                totalCost += v;
                if (!bookedDays.Contains(day))
                {
                    bookedDays.Add(day);
                }
            }
            else if (want == "family")
            {
                while (true)
                {
                    Console.WriteLine("which day you want to come?");
                    string dayInput = Console.ReadLine();
                    if (int.TryParse(dayInput, out int parsedDay) && parsedDay > 0)
                    {
                        day = parsedDay;
                        break;
                    }
                    Console.WriteLine("Invalid day. try again (enter a number).");
                }
                while (true)
                {
                    Console.WriteLine("do you want it with use some normal and vip room to see all films(normal offer)? or you want to ");
                    Console.WriteLine("be all room normal(good) or all room vip(perfect)?");
                    all = Console.ReadLine();
                    if (all == null) all = "";
                    string al = all.Trim().ToLower();
                    if (al == "normal")
                    {
                        v = 120;
                        Console.WriteLine("your cost is 120$ the time started is 10am and end in 6pm" + " and the day is " + day + " don't forget ");
                        break;
                    }
                    else if (al == "good")
                    {
                        v = 110;
                        Console.WriteLine("your cost is 110$ and  use normal6 repleace vip2 to Dwan of yona");
                        Console.WriteLine("and replace of vip4 to It film use normal7" + " and the day is " + day + " don't forget ");
                        break;
                    }
                    else if (al == "perfect")
                    {
                        v = 150;
                        Console.WriteLine("your cost is 150$ and use vip5 repleace normal2 to Star Worse");
                        Console.WriteLine("replace of normal4 to Once Upon Time film use vip6 and replace of normal5 to Why me?");
                        Console.WriteLine("film use vip7 " + " and the day is " + day + " don't forget ");
                        break;
                    }
                    Console.WriteLine("try again (type 'normal' or 'good' or 'perfect')");
                }

                bookedFilms.Add("Family offer (" + all + ")");
                totalCost += v;
                if (!bookedDays.Contains(day))
                {
                    bookedDays.Add(day);
                }
               
            }
        }

        public void familyoffer()
        {
            Console.WriteLine("we have offer to family that can every day stay in the cinama but you have to pay 120$");
            Console.WriteLine("if you tell yes to can see every film in this day you must to see film in some normal room ");
            Console.WriteLine("if you don't have and have to be every room is vip you must cost more then 150$ to use Other ");
            Console.WriteLine("vip rooms that we don't usually use and leave as a backup for when needed and if you want  to");
            Console.WriteLine(" all room be normal you must pay 110$ and use the Other normal rooms that we don't usually use ");
            Console.WriteLine("and leave as a backup for when needed...");
        }

        public void ShowSummary()
        {
            Console.WriteLine("\n=============================");
            Console.WriteLine("Summary of your bookings:");
            Console.WriteLine("Films you booked:");
            foreach (string t in bookedFilms)
            {
                Console.WriteLine("- " + t);
            }

            Console.WriteLine("");
            Console.Write("Days you booked: ");
            Console.WriteLine(string.Join(", ", bookedDays));
            Console.WriteLine("Total Cost: " + totalCost + "$");
            Console.WriteLine("=============================");
        }
    }

    class Program
    {
        static void Main()
        {
            film f = new film();
            f.Title = new string[5];

            Console.WriteLine("Welcome to best place to see the films");
            Console.WriteLine("The Film of my Cinema:");
            f.Title[0] = "Star Worse";
            f.Title[1] = "Dwan of Yona";
            f.Title[2] = "Once Upon Time";
            f.Title[3] = "It";
            f.Title[4] = "Why me?";

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(i + "-" + f.Title[i]);
            }

            Console.WriteLine("");
            f.familyoffer();

            string again = "";
            do
            {
                Console.WriteLine("");
                f.whatdoyouwant();

                Console.WriteLine("");
                Console.WriteLine("Do you want to book again (single or family)? yes/no");
                again = Console.ReadLine();

            } while (again == "yes");

            f.ShowSummary();
            Console.ReadKey();
        }
    }
}
