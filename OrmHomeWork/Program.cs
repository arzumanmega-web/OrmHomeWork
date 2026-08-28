using Microsoft.EntityFrameworkCore;
using OrmHomeWork.Models;

namespace OrmHomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AirlaneContext context = new AirlaneContext();

            var Pilot = new Pilot()
            {
                Name = "Carl",
                Surname = "Johson",
                FlyingHour = 4385
            };
            context.Add(Pilot);
            int count = context.SaveChanges();
            if (count != 0) { Console.WriteLine("Pilot Succesfully table"); }
            else { Console.WriteLine("Pilot Wrong table.!"); }
            /////////////////////////////
            var airplane = new Airplane()
            {
                Name = "Boeng500"
            };
            context.Add(airplane);
            int count2 = context.SaveChanges();
            if (count2 != 0) { Console.WriteLine("Airplane Succesfully table"); }
            else { Console.WriteLine("Airplane Wrong table.!"); }
            /////////////////////////////
            var city = new City()
            {
                Name = "Nyu-York"
            };
            context.Add(city);
            int count3 = context.SaveChanges();
            if (count3 != 0) { Console.WriteLine("City Succesfully table"); }
            else { Console.WriteLine("City Wrong table.!"); }
            //////////////////////////////
            var schudule = new Schedule()
            {
                FlyTime = new DateTime(2026, 09, 03, 14, 00, 00)
            };
            context.Add(schudule);
            int count4 = context.SaveChanges();
            if (count4 != 0) { Console.WriteLine("Schudule Succesfully table"); }
            else { Console.WriteLine("Schudule Wrong table.!"); }
            //////////////////////////////
            var ticket = new Ticket()
            {
                CityId = city.Id,
                PilotId = Pilot.Id,
                ScheduleId = schudule.Id,
                AirplaneId = airplane.Id
            };
            context.Add(ticket);
            int count5 = context.SaveChanges();
            if (count5 != 0) { Console.WriteLine("Ticket Succesfully table"); }
            else { Console.WriteLine("Ticket Wrong table.!"); }
            /////////////////////////////////
            var purchase = new Purchase()
            {
                TicketId = ticket.Id
            };
            context.Add(purchase);
            int count6 = context.SaveChanges();
            if (count6 != 0) { Console.WriteLine("Purchase Succesfully table"); }
            else { Console.WriteLine("Purchase Wrong table.!"); }


            Console.WriteLine("\n");

            var ticketer=context.Tickets.Include(a=>a.Airplane).Include(p=>p.Pilot).Include(c=>c.City).Include(s=>s.Schedule).ToList();

            foreach (var t in ticketer)
            {
                Console.WriteLine($">>>>>> Ticket: {t.Id} <<<<<<");
                Console.WriteLine($"PilotName: {t.Pilot?.Name} , PilotSurname: {t.Pilot?.Surname} , FlyingHour {t.Pilot?.FlyingHour} hour\nAirplane: {t.Airplane?.Name}\nCity: {t.City?.Name}\nSchudule: {t.Schedule?.FlyTime}\n");
            }
        // SQL KODU ASAGIDAKI LINKDEN GIRE BILERSINIZ
        //https://gist.github.com/arzumanmega-web/4db40e068fd724041e01f51c0f2557d4

        }
    }
}
