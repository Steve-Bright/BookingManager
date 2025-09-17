using System;
using System.Collections.Generic;

namespace  w3Lab{
    public class Manager{
        private string _name;
        private Department _department;
        private List<Booking> _appointments;

        public Manager(string name, Department department){
            _appointments = new List<Booking>();
            _name = name;
            _department = department;
        }

        public void MadeBooking(Booking booking){
            _appointments.Add(booking);
        }

        public void RemoveBooking(Booking booking){
            _appointments.Remove(booking);
        }

        public int AppointmentCount(){
            return _appointments.Count;
        }

        public int SearchBooking(string date, string time){
            int total = 0;
            foreach (Booking b in _appointments){
                if(b.Date == date && b.Time == time){
                    total ++;
                }
            }

            return total;
        }

        public void Print(){
            Console.WriteLine("Name " + _name);
            Console.WriteLine("Departments " + _department);
            foreach(Booking b in _appointments){
                Console.WriteLine("Date " + b.Date);
                Console.WriteLine("Time " + b.Time);
            }
        }

        public Booking this[int i]{
            get{ return _appointments[i]; }
        }

    }
}