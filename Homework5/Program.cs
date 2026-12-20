namespace Homework5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region #1
            Console.WriteLine("input: ");

            var arraysize = int.TryParse(Console.ReadLine(), out int n);

            if(!arraysize)
            {
                Console.WriteLine("enter a positive int");
                return;
            }

            int[] array = new int[n];

            for (int i = 0; i < n; i++)
            {
                array[i] = i + 1;
                Console.WriteLine(array[i]);
            }

            int[] massivi1 = new int[n / 2];
            int[] massivi2 = new int[(n + 1) / 2 ]; 

            int index1 = 0;
            int index2 = 0;

            foreach (var item in array)
            {
                if (item % 2 == 0)
                {
                    massivi1[index1++] = item;                   
                }
                else
                {
                    massivi2[index2++] = item;
                }
            }
            #endregion

            #region #2
            Console.WriteLine("massivi1: ");
            foreach (var item in massivi1)
            {
                Console.WriteLine(item);
            };
            Console.WriteLine("massivi2: ");
            foreach (var item in massivi2)
            {
                Console.WriteLine(item);
            }
            ;


            Dictionary<string, int> contacts = new Dictionary<string, int>()
            {
                {"demna", 599099654},
                {"giorgi", 599099655},
                {"nika", 599099656}
            }; 
            Console.WriteLine("Enter name: ");
            var name = Console.ReadLine();
            Console.WriteLine("Enter number: ");
            var addNumber = int.TryParse(Console.ReadLine(), out int number);



            if(!(name == " ") && addNumber)
            {
                contacts.Add(name, number);
            }
            else
            {
                Console.WriteLine("invalid input");
            }
            foreach (var contact in contacts)
            {
                Console.WriteLine($"Name: {contact.Key}, Number: {contact.Value}");
            }

            Console.WriteLine("would you like to remove a contact? y or n");
            if (Console.ReadLine() == "y")
            {
                Console.WriteLine("Enter name to remove: ");
                var removeName = Console.ReadLine();
                if (contacts.ContainsKey(removeName))
                {
                    contacts.Remove(removeName);
                    Console.WriteLine($"{removeName} removed.");
                }
                else
                {
                    Console.WriteLine("Contact not found.");
                }
            } 

            Console.WriteLine("Would you like to update a contact? y or n");
            if (Console.ReadLine() == "y")
            {
                Console.WriteLine("Enter name to update: ");
                var updatedName = Console.ReadLine();
                if(contacts.ContainsKey(updatedName))
                {
                    Console.WriteLine("Enter new number: ");
                    var updateNumber = int.TryParse(Console.ReadLine(), out int newNumber);
                    if (updateNumber)
                    {
                        contacts[updatedName] = newNumber;
                        Console.WriteLine($"{updatedName} updated.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid number input.");
                    }
            }
                else
                {
                    Console.WriteLine("Contact not found.");
                }
            }



            foreach (var contact in contacts)
            {
                Console.WriteLine($"Name: {contact.Key}, Number: {contact.Value}");
            }


            #endregion

            #region #3
            Console.WriteLine("input: ");
            var arraySize = int.TryParse(Console.ReadLine(), out int size);
            int[] nums = new int[size];

            Console.WriteLine("enter a number from 1 to 3 ");
            for (int i = 0; i < size; i++)
            {
                var input = int.TryParse(Console.ReadLine(), out int ricxvi);
                if ((ricxvi >= 1 && ricxvi <= 3))
                {
                    nums[i] = ricxvi;

                }
                else
                {
                    Console.WriteLine("invalid input");
                    i--;
                }
            }
            int[] nums1 = nums.Where(n => n == 1).ToArray();
            Console.WriteLine("1 appears " + nums1.Length + " times");
            int[] nums2 = nums.Where(x => x == 2).ToArray();
            Console.WriteLine("2 appears " + nums2.Length + " times");
            int[] nums3 = nums.Where(y => y == 3).ToArray();
            Console.WriteLine("3 appears " + nums3.Length + " times");

            #endregion




            #region #4
            int[] numbers = { 14, 87, 3, 56, 92, 41, 68, 25, 79, 10, 63, 38, 99, 47, 22 };

            Console.WriteLine("how many top score do you want to see?: ");
    
            var num = int.TryParse(Console.ReadLine(), out int topScores);
            for (int i = 1; i <= topScores; i++)
            {
                int maxNumber = numbers.Max();
                Console.WriteLine(maxNumber);
                numbers = numbers.Where(x => x != maxNumber).ToArray(); // visual studiom shemomtavaza :)
            }
            ;
            #endregion

        }
    }

}
