using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Channels;
using System.Timers;

namespace REALHABITTRACKER
{
    internal class Program
    {
        static string connectionBOSS = @"Data Source = realhabittracker.db";
        static void Main(string[] args)
        {
            using (var connection = new SqliteConnection(connectionBOSS))
            {
                connection.Open();
                var immaopenthisbitches = connection.CreateCommand();

                immaopenthisbitches.CommandText =
                    @"CREATE TABLE IF NOT EXISTS drinking_water (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      Occurence INTEGER,
                      Date TEXT,
                      TimeInterval INTEGER
                    );
                    
                    CREATE TABLE IF NOT EXISTS drinking_coffee (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Occurence INTEGER,
                    Date TEXT,
                    TimeInterval INTEGER
                    );

                    CREATE TABLE IF NOT EXISTS Exercising (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Occurence INTEGER,
                    Date TEXT,
                    Duration INTEGER
                    );

                    CREATE TABLE IF NOT EXISTS LearningProgramming (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Occurence INTEGER,
                    Date TEXT,
                    Duration INTEGER
                    );
                    ";
                immaopenthisbitches.ExecuteNonQuery();
                connection.Close();
            }
            UserMenu();
        }

        public class DrinkingWater
        {
            public DateTime Date { get; set; }
            public int Id { get; set; }
            public int Occurences { get; set; }
            public int TimeInterval { get; set; }

        }

        public class DrinkingCoffee
        {
            public DateTime Date { get; set; }
            public int Id { get; set; }
            public int Occurences { get; set; }
            public int TimeInterval { get; set; }

        }


        public class Exercising
        {
            public DateTime Date { get; set; }
            public int Id { get; set; }
            public int Occurences { get; set; }
            public int Duration { get; set; }

        }

        public class LearningProgrammming
        {
            public DateTime Date { get; set; }
            public int Id { get; set; }
            public int Occurences { get; set; }
            public int Duration { get; set; }
        }

        static void UserMenu ()
        {
            Boolean user_input_process = true;
            while (user_input_process)
            {
                Console.WriteLine("\n\n\n Hi Josea! Welcome to the Habit Tracker.\n\n\n");

                Console.WriteLine("What would you like to do during your time in the app?");
                Console.WriteLine("1.MAKE CHANGES TO DrinkingWaterHabit");
                Console.WriteLine("2.MAKE CHANGES TO DrinkingCoffeeHabit");
                Console.WriteLine("3.MAKE CHANGES TO ExercisingHabit");
                Console.WriteLine("4.MAKE CHANGES TO LearningProgrammingHabit");
                Console.WriteLine("5.EXIT THE APPLICATION");


                var WhichChanges = TurnToNumberMethod("Please enter your decision");

                switch (WhichChanges)
                {
                    case 1:
                        AccessDrinkingWaterHabit();
                        break;
                    case 2:
                        AccessDrinkingCoffeeHabit();
                        break;
                    case 3:
                        AccessExercisingHabit();
                        break;
                    case 4:
                        AccessingLearningProgrammingHabits();
                        break;
                    default:
                        Console.WriteLine("Invalid keyword");
                        user_input_process = false;
                        break;
                }
            }
        }

         internal static int TurnToNumberMethod(string promptmessage)
        {
            Console.WriteLine(promptmessage);
            string initialinput = Console.ReadLine();
            int turnitbro;

            while(!int.TryParse(initialinput, out turnitbro))
            {
                Console.WriteLine("Pretty sure that's not a number bro. Please try again!");
                initialinput = Console.ReadLine();
            }

            if (turnitbro == 5)
            {
                Console.WriteLine("Thank you for using this app!");
                Environment.Exit(0);
            }
            return turnitbro;
        }

        internal static string GetDateInput()
        {
            Console.WriteLine("Please enter the date today: (MM-DD-YYYY)");
            String dateToday = Console.ReadLine();

            while (!DateTime.TryParseExact(dateToday, "MM-dd-yyyy", new CultureInfo("en-US"), DateTimeStyles.None, out _))
            {
                Console.WriteLine("INVALID TIME FORMAT. Please try again");
                dateToday = Console.ReadLine();
            }
            return dateToday;

        }

        private static void AccessDrinkingWaterHabit()
        {
            Console.WriteLine("\n Hi Josea! Welcome to the DrinkingWaterHabitTracker.\n");

            Console.WriteLine("What would you like to do during your time in the app?");
            Console.WriteLine("1.INSERT DATA");
            Console.WriteLine("2.DELETE DATA");
            Console.WriteLine("3.UPDATE DATA");
            Console.WriteLine("4.ACCESS ALL DATA");
            Console.WriteLine("5.GO BACK TO THE MAIN MENU");

            Console.WriteLine();
            var DecisionForDrinking = TurnToNumberMethod("Please enter your candid decision!");

            switch (DecisionForDrinking)
            {
                case 1:
                    InsertDrinkingWater();
                    break;
                case 2:
                    DeleteDrinkingWater();
                    break;
                case 3:
                    UpdateDrinkingWater();
                    break;
                case 4:
                    AccessAllDrinkingWater();
                    break;
                default:
                    Console.WriteLine("Invalid keyword");
                    UserMenu();
                    break;
            }

        }

        private static void InsertDrinkingWater()
        {
            String date = GetDateInput();

            int occurences = TurnToNumberMethod("How many times did you drink today?");
            int timeinterval = TurnToNumberMethod("What is the time interval (in hours) ?");

            using (var connectforinsert = new SqliteConnection(connectionBOSS))
            {
                connectforinsert.Open();
                var insertdrinkingwater = connectforinsert.CreateCommand();
                insertdrinkingwater.CommandText = $"INSERT into drinking_water (date, occurence, timeinterval) VALUES('{date}', '{occurences}', '{timeinterval}')";
                insertdrinkingwater.ExecuteNonQuery();
                connectforinsert.Close();
            }
            UserMenu();
        }

        private static void DeleteDrinkingWater()
        {
            Console.Clear();
            AccessAllDrinkingWater();
            var deletethisrecordedid = TurnToNumberMethod("Enter the ID of the data you want to delete");
            using (var connectionfordelete = new SqliteConnection(connectionBOSS))
            {
                connectionfordelete.Open();
                var deletedata = connectionfordelete.CreateCommand();
                deletedata.CommandText = $"DELETE from drinking_water WHERE Id = '{deletethisrecordedid}' ";
                int countrow = deletedata.ExecuteNonQuery();

                if (countrow == 0)
                {
                    Console.WriteLine("The ID of the data that you entered does not exist in the database");
                    DeleteDrinkingWater();
                }


                Console.WriteLine($"The ID:{deletethisrecordedid} and accompanied data have been deleted from the system");
                connectionfordelete.Close();
                UserMenu();
            }

        }

        private static void UpdateDrinkingWater()
        {
            Console.Clear();
            AccessAllDrinkingWater();

            var updaterecordedid = TurnToNumberMethod("Please enter the ID of the data you want to modify");

            using (var connectionforupdatedrinkingwater = new SqliteConnection(connectionBOSS))
            {
                connectionforupdatedrinkingwater.Open();
                var updatedrinkingwater = connectionforupdatedrinkingwater.CreateCommand();
                updatedrinkingwater.CommandText = $" SELECT EXISTS(SELECT 1 FROM drinking_water WHERE Id = '{updaterecordedid}'";
                int matchedatas = Convert.ToInt32(updatedrinkingwater.ExecuteScalar());

                if (matchedatas == 0)
                {
                    Console.WriteLine($"This Id: {updaterecordedid} does not match any existing data");
                    UpdateDrinkingWater();
                }

                string updatedate = GetDateInput();
                int updateoccurences = TurnToNumberMethod("Please enter the updated number of occurences");
                int updatedtimeinterval = TurnToNumberMethod("Please enter the updated number of TimeInterval");

                var updatedrinkingwaterparttwo = connectionforupdatedrinkingwater.CreateCommand();
                updatedrinkingwaterparttwo.CommandText = $"UPDATE drinking_water SET occurence = {updateoccurences}, date = {updatedate}, timeinterval = {updatedtimeinterval} WHERE Id = {updaterecordedid} ";
                updatedrinkingwaterparttwo.ExecuteNonQuery();
                connectionforupdatedrinkingwater.Close();
            }
            UserMenu();
        }

        private static void AccessAllDrinkingWater()
        {
            Console.Clear();
            using (var connectionforaccessdrinkingwater = new SqliteConnection(connectionBOSS))
            {
                connectionforaccessdrinkingwater.Open();
                var accessalldrinkingwater = connectionforaccessdrinkingwater.CreateCommand();
                accessalldrinkingwater.CommandText = $" SELECT * FROM drinking_water";
                List<DrinkingWater> datafordrinkingwater = new();
                SqliteDataReader readerforaccess = accessalldrinkingwater.ExecuteReader();

                if (readerforaccess.HasRows)
                {
                    while (readerforaccess.Read())
                    {
                        datafordrinkingwater.Add(new DrinkingWater
                        {
                            Id = readerforaccess.GetInt32(0),
                            Occurences = readerforaccess.GetInt32(1),
                            Date = DateTime.ParseExact(readerforaccess.GetString(2), "MM-dd-yyyy", new CultureInfo("en-US")),
                            TimeInterval = readerforaccess.GetInt32(3)
                        });

                    }
                }
                else
                {
                    Console.WriteLine("No data found");
                }

                connectionforaccessdrinkingwater.Close();
                Console.WriteLine("--------------------------------------\n");

                foreach (var datatable in datafordrinkingwater)
                {
                    Console.WriteLine($"Id: {datatable.Id} -- Occurences: {datatable.Occurences} -- Date: {datatable.Date.ToString("MM-dd-yyyy")} -- TimeInterval: {datatable.TimeInterval}");
                }
                Console.WriteLine("--------------------------------------\n");
            }

        }


        private static void AccessDrinkingCoffeeHabit()
        {
            Console.WriteLine("\n\n\n Hi Josea! Welcome to the DrinkingWaterHabitTracker.\n\n\n");

            Console.WriteLine("What would you like to do during your time in the app?");
            Console.WriteLine("1.INSERT DATA");
            Console.WriteLine("2.DELETE DATA");
            Console.WriteLine("3.UPDATE DATA");
            Console.WriteLine("4.ACCESS ALL DATA");
            Console.WriteLine("5.EXIT THE APPLICATION");


            int proceeddrinkingcoffee = TurnToNumberMethod("\n\n\nWhat would you like to do?\n\n\n");

            switch (proceeddrinkingcoffee)
            {
                case 1:
                    InsertCoffeeDrinkingHabit();
                    break;
                case 2:
                    DeleteCoffeeDrinkingHabit();
                    break;
                case 3:
                    UpdateCoffeeDrinkingHabit();
                    break;
                case 4:
                    AccessAllCoffeeDrinkingHabit();
                    break;
                default:
                    Console.WriteLine("Invalid keyword");
                    break;
            }

      }

        private static void InsertCoffeeDrinkingHabit()
        {
            Console.Clear();
            using (var connectioninsertcofffee = new SqliteConnection (connectionBOSS))
            {
                connectioninsertcofffee.Open();
                var insertcoffeedrinking = connectioninsertcofffee.CreateCommand();

                int occurence = TurnToNumberMethod("How many times did you engage in this habit today?");
                String dateToday = GetDateInput();
                int timeInterval = TurnToNumberMethod("Please specify the time interval (in hours)");

                insertcoffeedrinking.CommandText = $"INSERT into drinking_coffee (occurence,date,timeinterval) VALUES ('{occurence}', '{dateToday}', '{timeInterval}')";
                insertcoffeedrinking.ExecuteNonQuery();
                connectioninsertcofffee.Close();
            }
            UserMenu();
        }

        private static void DeleteCoffeeDrinkingHabit()
        {
            Console.Clear();
            AccessAllCoffeeDrinkingHabit();
            using (var deletecoffeeconnection = new SqliteConnection(connectionBOSS))
            {
                deletecoffeeconnection.Open();
                var deletecoffee = deletecoffeeconnection.CreateCommand();

                int deletecoffeeID = TurnToNumberMethod("Please enter the ID of the data entry that you would like to delete from the database");
                deletecoffee.CommandText = $"DELETE FROM drinking_coffee WHERE Id = {deletecoffeeID}";
                int countrows = deletecoffee.ExecuteNonQuery();
                if (countrows == 0)
                {
                    Console.WriteLine("No existing data has matched your input");
                    DeleteCoffeeDrinkingHabit();
                }

                Console.WriteLine("Entry has been deleted");

                deletecoffeeconnection.Close();
            }
            UserMenu();

        }

        private static void UpdateCoffeeDrinkingHabit()
        {
            Console.Clear();
            AccessAllCoffeeDrinkingHabit();
            using (var updatecoffeeconnection = new SqliteConnection(connectionBOSS))
            {
                updatecoffeeconnection.Open();
                var updatecoffeematch = updatecoffeeconnection.CreateCommand();

                int matchID = TurnToNumberMethod("Please enter the ID of the entry that you wish to update");

                updatecoffeematch.CommandText = $"SELECT EXISTS( SELECT 1 FROM drinking_coffee WHERE Id = {matchID}";
                int matchedatas = Convert.ToInt32(updatecoffeematch.ExecuteScalar());

                if (matchedatas == 0)
                {
                    Console.WriteLine("No entry with such ID exists");
                    DeleteCoffeeDrinkingHabit();
                }

                String updatedatecoffee = GetDateInput();
                int updateoccurececoffee = TurnToNumberMethod("Please enter the the changes you would like to make on the date of this entry");
                int updateTimeInterval = TurnToNumberMethod("Please enter the change you would like to make on the TimeInterval of this entry");

                var updatecoffee = updatecoffeeconnection.CreateCommand();
                updatecoffee.CommandText = $"UPDATE FROM drinking_coffee SET occurence = {updateoccurececoffee}, date = {updatedatecoffee}, timeinterval = {updateTimeInterval}, WHERE Id = {matchID}";
                updatecoffee.ExecuteNonQuery();

                updatecoffeeconnection.Close();
            }
            UserMenu();

        }

        private static void AccessAllCoffeeDrinkingHabit()
        {
            Console.Clear();
            using (var allcoffee = new SqliteConnection(connectionBOSS))
            {
                allcoffee.Open();
                var accessallcoffee = allcoffee.CreateCommand();
                accessallcoffee.CommandText = "SELECT * FROM drinking_coffee";
                List <DrinkingCoffee> datacoffee= new();
                SqliteDataReader datacoffeereader = accessallcoffee.ExecuteReader();

                if (datacoffeereader.HasRows)
                {
                    while (datacoffeereader.Read())
                    {
                        datacoffee.Add(new DrinkingCoffee
                        {
                            Id = datacoffeereader.GetInt32(0),
                            Occurences = datacoffeereader.GetInt32(1),
                            Date = DateTime.ParseExact(datacoffeereader.GetString(2), "MM-dd-yyyy", new CultureInfo("en-US")),
                            TimeInterval = datacoffeereader.GetInt32(3)
                        });

                    }
                }
                else
                {
                    Console.WriteLine("No data regarding the coffee drinking habit are found in the database");
                    AccessAllCoffeeDrinkingHabit();
                }

                Console.WriteLine("\n--------------------------------------------------\n");

                foreach (var coffee in datacoffee)
                {
                    Console.WriteLine($"ID:{coffee.Id} --- Occurences: {coffee.Occurences} --- Date: {coffee.Date.ToString("MM-dd-yyyy")} --- TimeInterval: {coffee.TimeInterval}");
                }

                Console.WriteLine("\n--------------------------------------------------\n");
            }
            UserMenu();
        }
        private static void AccessExercisingHabit()
        {
            Console.WriteLine("\n\n\n Hi Josea! Welcome to the DrinkingWaterHabitTracker.\n\n\n");

            Console.WriteLine("What would you like to do during your time in the app?");
            Console.WriteLine("1.INSERT DATA");
            Console.WriteLine("2.DELETE DATA");
            Console.WriteLine("3.UPDATE DATA");
            Console.WriteLine("4.ACCESS ALL DATA");
            Console.WriteLine("5.EXIT THE APPLICATION");

            int proceedexercisinghabits = TurnToNumberMethod("Please enter your decision");

            switch (proceedexercisinghabits)
            {
                case 1:
                    InsertExercisingHabit();
                    break;
                case 2:
                    DeleteExercisingHabits();
                    break;
                case 3:
                    UpdateExercisingHabit();
                    break;
                case 4:
                    AccessAllExercisingHabit();
                    break;
                default:
                    Console.WriteLine("Invalid Keyword");
                    break;
            }



        }

        private static void InsertExercisingHabit()
        {
            Console.Clear();

            using (var insert_exercising_habit_connection = new SqliteConnection(connectionBOSS))
            {
                String dateToday = GetDateInput();
                int occurence_exercising = TurnToNumberMethod("How many times did you engage in this activity today");
                int duration_exercising = TurnToNumberMethod("Specify the duration of the activity (in hours)");
                insert_exercising_habit_connection.Open();
                var insertexercising = insert_exercising_habit_connection.CreateCommand();
                insertexercising.CommandText = $"INSERT INTO Exercising (date, occurence, duration) VALUES ('{dateToday}', '{occurence_exercising}', '{duration_exercising}')";
                insertexercising.ExecuteNonQuery();

                insert_exercising_habit_connection.Close();

            }

        }

        private static void DeleteExercisingHabits()
        {
            Console.Clear();
            AccessAllCoffeeDrinkingHabit();
            using (var deleteexercising_connection = new SqliteConnection(connectionBOSS))
            {
                deleteexercising_connection.Open();
                var delete_exercising = deleteexercising_connection.CreateCommand();
                int delete_exercising_ID = TurnToNumberMethod("Please enter the ID of the data entry you wish to erase from the database");
                delete_exercising.CommandText = $"DELETE FROM Exercising WHERE Id = {delete_exercising_ID}";
                int count_if_exists = delete_exercising.ExecuteNonQuery();

                if (count_if_exists == 0)
                {
                    Console.WriteLine("The ID you entered does not exist in the database");
                    DeleteExercisingHabits();
                }

                deleteexercising_connection.Close();
            }
            UserMenu();
        }

        private static void UpdateExercisingHabit()
        {
            Console.Clear();
            AccessAllExercisingHabit();

            using (var update_exercising_connection = new SqliteConnection(connectionBOSS))
            {
                update_exercising_connection.Open();

                int update_id = TurnToNumberMethod("Please enter the ID of the entry you wish to update");

                var exercising_checkif_exists = update_exercising_connection.CreateCommand();
                exercising_checkif_exists.CommandText = $"SELECT EXISTS(SELECT 1 FROM Exercising WHERE Id = {update_id}";

                int match = Convert.ToInt32((exercising_checkif_exists.ExecuteScalar()));

                if (match == 0)
                {
                    Console.WriteLine("The ID you entered does not match any data entry in the database");
                    UpdateExercisingHabit();
                }

                String dateToday = GetDateInput();
                int occurence_exercising = TurnToNumberMethod("Please enter the updated number of occurences");
                int duration_exercising = TurnToNumberMethod("Please enter the updated duration");
                var update_exercising = update_exercising_connection.CreateCommand();
                update_exercising.CommandText = $"UPDATE Exercising SET occurence ={occurence_exercising}, date = '{dateToday}', duration = {duration_exercising} WHERE Id = {update_id}";
                update_exercising.ExecuteNonQuery();
                update_exercising_connection.Close();
            }
            UserMenu();

        }

        private static void AccessAllExercisingHabit()
        {
            Console.Clear();

            using (var accessallexercising_connection = new SqliteConnection(connectionBOSS))
            {
                accessallexercising_connection.Open();
                var accessall_exercising = accessallexercising_connection.CreateCommand();
                accessall_exercising.CommandText = "SELECT * FROM Exercising";
                accessall_exercising.ExecuteNonQuery();
                List<Exercising> data_exercising = new();
                SqliteDataReader reader_exercising = accessall_exercising.ExecuteReader();

                if (reader_exercising.HasRows)
                {
                    while(reader_exercising.Read())
                    {
                        data_exercising.Add(new Exercising()
                        {
                            Id = reader_exercising.GetInt32(0),
                            Occurences = reader_exercising.GetInt32(1),
                            Date = DateTime.ParseExact(reader_exercising.GetString(2), "MM-dd-yyyy", new CultureInfo("en-US")),
                            Duration = reader_exercising.GetInt32(3)

                        });
                    }
                }
                else
                {
                    Console.WriteLine("No records exist");
                    UserMenu();
                }

                Console.WriteLine("\n\n\n ------------------------------------------------------------------------------------------------------------------------------\n\n\n");

                foreach (var exercising in data_exercising)
                {
                    Console.WriteLine($" ID: {exercising.Id} --- Occurence: {exercising.Occurences} --- Date: {exercising.Date.ToString("MM-dd-yyyy")} DURATION: {exercising.Duration}");
                }

                Console.WriteLine("\n\n\n ------------------------------------------------------------------------------------------------------------------------------\n\n\n");
            }
            UserMenu();
        }


        private static void AccessingLearningProgrammingHabits()
        {
            Console.WriteLine("\n\n\n Hi Josea! Welcome to the DrinkingWaterHabitTracker.\n\n\n");

            Console.WriteLine("What would you like to do during your time in the app?");
            Console.WriteLine("1.INSERT DATA");
            Console.WriteLine("2.DELETE DATA");
            Console.WriteLine("3.UPDATE DATA");
            Console.WriteLine("4.ACCESS ALL DATA");
            Console.WriteLine("5.EXIT THE APPLICATION");

            int proceed_programming = TurnToNumberMethod("Please enter your decision");

            switch (proceed_programming)
            {
                case 1:
                    InsertProgrammingHabit();
                    break;
                case 2:
                    DeleteProgrammingHabit();
                    break;
                case 3:
                    UpdateProgrammingHabit();
                    break;
                case 4:
                    AccessAllProgrammingHabit();
                    break;
                default:
                    Console.WriteLine("Invalid Keyword");
                    break;
            }
        }

        private static void InsertProgrammingHabit()
        {
            Console.Clear();
            using (var insert_programming_connection = new SqliteConnection(connectionBOSS))
            {
                insert_programming_connection.Open();
                var insert_programming = insert_programming_connection.CreateCommand();

                String dateToday = GetDateInput();
                int occurence_programming = TurnToNumberMethod("How many times did you engage in this activity");
                int duration_programming = TurnToNumberMethod("How long did you engage in such activity (in hours)");

                insert_programming.CommandText = $"INSERT INTO LearningProgramming (date, occurence, duration) VALUES ('{dateToday}', '{occurence_programming}', '{duration_programming}')";
                insert_programming.ExecuteNonQuery();
                insert_programming_connection.Close();
            }
            UserMenu();
        }

        private static void DeleteProgrammingHabit()
        {
            Console.Clear();
            AccessAllProgrammingHabit();
            using (var delete_programming_connection = new SqliteConnection(connectionBOSS))
            {
                delete_programming_connection.Open();
                var delete_programming = delete_programming_connection.CreateCommand();
                int programming_ID = TurnToNumberMethod("Please enter the ID of the data entry you wish to erase from the database");
                delete_programming.CommandText = $"DELETE FROM LearningProgramming WHERE Id = {programming_ID}";
                int matched_IDS = delete_programming.ExecuteNonQuery();

                if (matched_IDS == 0)
                {
                    Console.WriteLine("The ID that you entered does not exist in the database");
                    DeleteProgrammingHabit();
                }

                delete_programming_connection.Close();
            }
            UserMenu();
        }

        private static void UpdateProgrammingHabit()
        {
            Console.Clear();
            AccessAllProgrammingHabit();

            using (var update_programming_connection = new SqliteConnection(connectionBOSS))
            {
                update_programming_connection.Open();
                var check_if_exists_programming = update_programming_connection.CreateCommand();
                int check_if_exists_ID = TurnToNumberMethod("Please enter the ID of the entry that you wish to update");
                check_if_exists_programming.CommandText = $" SELECT EXISTS(SELECT 1 FROM LearningProgramming WHERE Id = {check_if_exists_ID})";
                int countrows = Convert.ToInt32(check_if_exists_programming.ExecuteScalar());

                if (countrows == 0)
                {
                    Console.WriteLine("An entry with the ID you indicated does not exist in the database");
                    UpdateProgrammingHabit();
                }

                String date = GetDateInput();
                int occurences_update_programming = TurnToNumberMethod("Enter the updated value of occurences");
                int duration_update_programming = TurnToNumberMethod("Enter the updated value of the duration");

                var update_programming = update_programming_connection.CreateCommand();
                update_programming.CommandText = $"UPDATE LearningProgramming SET occurence = {occurences_update_programming}, date ='{date}', duration = {duration_update_programming} WHERE Id = {check_if_exists_ID}";
                update_programming.ExecuteNonQuery();
                update_programming_connection.Close();

            }
            UserMenu();

        }

        private static void AccessAllProgrammingHabit()
        {
            Console.Clear();
            using (var access_all_programming_connection = new SqliteConnection(connectionBOSS))
            {
                access_all_programming_connection.Open();
                var access_all_programming = access_all_programming_connection.CreateCommand();
                access_all_programming.CommandText = "SELECT * FROM LearningProgramming";
                access_all_programming.ExecuteNonQuery();
                List<LearningProgrammming> data_programming = new();
                SqliteDataReader reader_programming = access_all_programming.ExecuteReader();

                if (reader_programming.HasRows)
                {
                    while (reader_programming.Read())
                    {
                        data_programming.Add(new LearningProgrammming()
                        {
                            Id = reader_programming.GetInt32(0),
                            Occurences = reader_programming.GetInt32(1),
                            Date = DateTime.ParseExact(reader_programming.GetString(2), "MM-dd-yyyy", new CultureInfo("en-US")),
                            Duration = reader_programming.GetInt32(3)

                        });

                    }
                }
                else
                {
                    Console.WriteLine("No data exists");
                    AccessAllProgrammingHabit();
                }

                foreach (var programming in data_programming)
                {
                    Console.WriteLine($" ID: {programming.Id} -- DATE: {programming.Date.ToString("MM-dd-yyyy")} -- OCCURENCE: {programming.Occurences} -- DURATION: {programming.Duration}");
                }

                access_all_programming_connection.Close();
            }

        }
    }


}
