namespace Assignment_OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01_Part01

            /*
              Identify the type of relationship in each scenario below
            (Inheritance, Association, Aggregation, Composition, or Dependency):

                a) A University has Departments. If the university is closed, the departments no longer exist.
                b) A Driver uses a Car. The driver does not own the car.
                c) A Dog is an Animal.
                d) A Team has Players. If the team is deleted, the players still exist.
                e) A method receives a Logger as a parameter and calls it inside the method only.
             
             */


            /*
             
             a) Composition - The University and Departments have a composition relationship because the departments cannot exist without the university
            b) Association - The Driver and Car have an association relationship because the driver uses the car but does not own it and the car can be used by different drivers
              c) Inheritance - The Dog and Animal have an inheritance relationship because a Dog is type of Animal
             d) Aggregation - The Team and Players have an aggregation relationship because the players can exist without the team and If the team is deleted the players still exist.
             e) Dependency - The method and Logger have a dependency relationship because the Logger is used only inside a method,not stired as a field and the Logger is not a part of the method and can exist independently
             */

            #endregion
        }
    }
}
