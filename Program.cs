using System.Collections;

namespace session3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part01 hashingTable
            //Hashtable phoneBook = new Hashtable(new StringEqualityComparer())
            // // Adding elements to the hashtable
            //{
            //    { "ola", 10259 },
            //    { "mundo", 10260 },
            //    { "amr", 10261 }

            //};
            //or using Add method
            //phoneBook.Add("ola", 10259);
            //phoneBook.Add("mundo", 10260);
            //phoneBook.Add("amr", 10261); 

            ///loop through the phoneBook
            ///-1 
            ///foreach (var item in phoneBook)
            ///{
            ///    Console.WriteLine(item);
            ///}
            ///-2 DictionaryEntry
            ///foreach (DictionaryEntry item in phoneBook)
            ///{
            ///    Console.WriteLine($"{item.Key} : {item.Value}");
            ///}
            ///-3 
            ///to print keys only
            ///foreach (string item in phoneBook.Keys)
            ///{
            ///    Console.WriteLine(item);
            ///}
            ///to print values only
            ///foreach (int item in phoneBook.Values)
            ///{
            ///    Console.WriteLine(item);
            ///}


            ///indexer
            ///Console.WriteLine(phoneBook["ola"]); //=> 10259 // accessing value by key //gets the value associated with the key "ola"
            ///phoneBook["ola"]= 10258; // updating value associated with the key "ola"
            ///Console.WriteLine(phoneBook["ola"]); 
            ///phoneBook["newKey"] = 10262; // adding new key-value pair

            /// add element
            ///if (!phoneBook.ContainsKey("newKey"))
            ///{
            ///    phoneBook.Add("ola", 10504);
            ///}
            ///else
            ///{
            ///    Console.WriteLine("Key already exists.");
            ///}
            ///phoneBook.Add("Ola", 10504);
            #endregion

            #region part02 Dictionary
            //Dictionary<string, int> phoneBook = new Dictionary<string, int>()
            //{
            //    { "ola", 10259 },
            //    { "mundo", 10260 },
            //    { "amr", 10261 }
            // };
            // loop through the phoneBook
            #region looping
            //foreach (KeyValuePair<string, int> item in phoneBook)
            //{
            //    Console.WriteLine(item);
            //}
            //// to print keys only
            //foreach (string item in phoneBook.Keys)
            //{
            //    Console.WriteLine(item);
            //}
            //// to print values only
            //foreach (int item in phoneBook.Values)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region indexer
            //// getter
            //Console.WriteLine(phoneBook["ola"]);
            //// setter
            //phoneBook["ola"] = 10250558; // updating value associated with the key "ola"
            //Console.WriteLine(phoneBook["ola"]);
            //-------------------------------
            // adding new key-value pair
            //phoneBook["newKey"] = 10262; // adding new key-value pair
            //// found => update
            //// not found => add
            //foreach (KeyValuePair<string, int> item in phoneBook)
            //{
            //    Console.WriteLine(item);
            //}

            ////search for a key
            //bool result = phoneBook.TryGetValue("ola", out int value);
            //Console.WriteLine(result);
            //Console.WriteLine(value);

            ////  if the key is not found => 
            //if (phoneBook.ContainsKey("ali"))
            //{
            //    Console.WriteLine(phoneBook.Values);
            //}
            //else
            //{
            //    Console.WriteLine("sorry is not valid");
            //}




            #endregion

            #region array in dictionary
            //KeyValuePair<string, int>[] phoneBookArray = 
            //{
            //    new ("ola", 10259),
            //    new KeyValuePair<string, int>("mundo", 10262), //new KeyValuePair<string, int>("mundo", new int[]{10261, 10262}),
            //    new KeyValuePair<string, int>("amr", 102591),
            //    new("Ola", 10250558)
            //};
            //Dictionary<string, int> phoneBook = new Dictionary<string, int>(phoneBookArray,new StringEqualityComparer());
            //foreach (var phone in phoneBookArray) 
            //{ 
            //    Console.WriteLine(phone);
            //}

            #endregion

            #region example02
            //Employee e01= new Employee(1, "Ola", 11000);
            //Employee e02 = new Employee(2, "Mundo", 20000);
            //Employee e03 = new Employee(3, "Amr", 3000);
            //Employee e04 = new Employee(3, "Amr", 3000);


            //Dictionary<Employee,string>employees = new Dictionary<Employee, string>()
            //{
            //    [e01]="the first",
            //    [e02]="the second",
            //    [e03]= "the third",
            //    [e04]= "the fourth"
            //};
            //foreach(var item in employees)
            //{
            //    Console.WriteLine($"{item.Key} => {item.Value}");
            //}

            #endregion

            #endregion

            #region sorted dictionary
            #region ex01
            //SortedDictionary<string, int> sortedPhoneBook = new SortedDictionary<string, int>(new StringComparer())
            //{
            //    ["ola"] = 10259,
            //    ["mundo"] = 10260,
            //    ["amr"] = 10261,
            //    ["nader"] = 5666,
            //    ["ali"] = 10262,
            //    ["mohamed"] = 10263
            //};
            //foreach (var item in sortedPhoneBook)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion


            #region 02
            //Employee e01 = new Employee(1, "Ola", 11000);
            //Employee e02 = new Employee(2, "Mundo", 20000);
            //Employee e03 = new Employee(3, "Amr", 3000);
            ////Employee e04 = new Employee(3, "Amr", 3000);


            //SortedDictionary<Employee, string> employees = new SortedDictionary<Employee, string>()
            //{
            //    [e03] = "the third",
            //    [e02] = "the second",
            //    //[e04] = "the fourth",
            //    [e01] = "the first"
            //};
            //foreach (var item in employees)
            //{
            //    Console.WriteLine($"{item.Key} => {item.Value}");
            //}
            #endregion
            #endregion

            #region sortedlist
            //SortedList<string, int> sortedPhoneBook = new SortedList<string, int>()
            //{
            //    ["ola"] = 10259,
            //    ["mundo"] = 10260,
            //    ["amr"] = 10261,
            //    ["nader"] = 5666,
            //    ["ali"] = 10262,
            //    ["mohamed"] = 10263
            //};
            //int num = sortedPhoneBook.GetValueAtIndex(1);
            //Console.WriteLine(num);
            //string name = sortedPhoneBook.GetKeyAtIndex(1);
            //Console.WriteLine(name);
            //foreach (var item in sortedPhoneBook)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region HashSet
            #region ex01
            //HashSet<string> names = new HashSet<string>(new StringEqualityComparer());
            //names.Add("Ola");
            //names.Add("mundo");
            //names.Add("Amr");
            //names.Add("Ola"); // will not be added again because HashSet does not allow duplicates
            //foreach (string name in names)
            //{
            //    Console.WriteLine(name);
            //}  
            #endregion
            #region ex02



            //HashSet<Employee> employees = new HashSet<Employee>()
            //{
            //    new Employee(10, "nour", 20_000),
            //    new Employee(20, "ali", 10_000),
            //    new Employee(30, "ola", 5_000),
            //    new Employee(40, "nader", 1_000),
            //    new Employee(10, "nour", 20_000),

            //};
            //foreach(var item in employees)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region ex03
            //HashSet<Cars> cars = new HashSet<Cars>();
            //cars.Add(new Cars(1, "Toyota", 120.5m));
            //cars.Add(new Cars(2, "Honda", 130.0m));
            //cars.Add(new Cars(3, "Ford", 140.0m));
            //cars.Add(new Cars(1, "Toyota", 120.5m)); // will not be added again because HashSet does not allow duplicates
            //foreach (var car in cars)
            //{
            //    Console.WriteLine(car);
            //}
            #endregion

            HashSet<int> number01 = new HashSet<int>() { 1,2,3,4,5,6};
            HashSet<int> number02 = new HashSet<int>() { 1, 2, 3, 4, 5, 6 ,7,8,9};
            number01.UnionWith(number02);
            foreach (int item in number02)
            {
                Console.WriteLine(item);
            }

            #endregion

        }
    }
}
