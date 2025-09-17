using System;
using NUnit.Framework;


namespace  w3Lab{
    [TestFixture()]
    public class ManagerTest{

        [Test()]
        public void TestMadeBooking(){
            Manager managerOne = new Manager("Swam Htet", Department.IT);
            Booking b1 = new Booking("20/09/2025", "9am");


            managerOne.MadeBooking(b1);
            Assert.AreEqual(managerOne.AppointmentCount(), 1);
        }

        [Test()]
        public void TestCancelBooking(){
            Manager managerOne = new Manager("Swam Htet", Department.IT);
            Booking b1 = new Booking("20/09/2025", "9am");


            managerOne.MadeBooking(b1);
            managerOne.RemoveBooking(b1);

            Assert.AreEqual(managerOne.AppointmentCount(), 0);
        }

        [Test()]
        public void TestSearchBooking(){
            Manager managerOne = new Manager("Swam Htet", Department.IT);
            Booking b1 = new Booking("20/09/2025", "9am");
            Booking b2 = new Booking("21/09/2025", "9am");

            managerOne.MadeBooking(b1);
            managerOne.MadeBooking(b2);
            int count = managerOne.SearchBooking("20/09/2025", "9am");

            Assert.AreEqual(count, 1);
        }

        [Test()]
        public void TestIndexer(){
            Manager managerOne = new Manager("Swam Htet", Department.IT);
            Booking b1 = new Booking("20/09/2025", "9am");
            Booking b2 = new Booking("21/09/2025", "9am");
            Booking b3 = new Booking("22/09/2025", "9am");

            managerOne.MadeBooking(b1);
            managerOne.MadeBooking(b2);
            managerOne.MadeBooking(b3);

            Assert.AreEqual(managerOne[0], b1);
        }
    }
}