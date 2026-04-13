namespace ADV03
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Exercise1
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            Console.WriteLine("\n---AllGradess---");
            foreach (int grade in grades) Console.Write($"{grade}  ");
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"Number of elements:{grades.Count}");

            Console.WriteLine($"First :{grades.First()} , Last: {grades.Last()} ");

            Console.WriteLine("\n---Elemants after sorting---");
            grades.Sort();
            foreach (int grade in grades) Console.Write($"{grade}  ");
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("\n--- the first grade above 90 ---");
            int ElementAbove90 = grades.Find(g => g > 90);
            Console.WriteLine(ElementAbove90);

            Console.WriteLine("\n--- all grades below 75 ---");
            foreach (int it in grades)
            {
                if (it < 75)
                    Console.WriteLine(it);
            }

            //Remove all failing grades (below 75)
            grades.RemoveAll(g => g < 75);

            //Create a List<string> where each grade becomes "Grade: X"
            List<string> GradeX = new();
            foreach (int grade in grades)
            {
                GradeX.Add($"Grade: {grade}");
            }




            #endregion
            #region Exercise2
            SortedList<int, string> marks = new()
            {
                [500] = "Ahmed",
                [200] = "Sara",
                [800] = "Ali",
                [350] = "Mona"
            };
            Console.WriteLine("\n--- All Entries ---");
            foreach (var it in marks)
            {
                Console.WriteLine($"{it.Key} , {it.Value}");
            }

            Console.WriteLine("\n--- First Key & Value ---");
            Console.WriteLine($"Key: {marks.Keys[0]} , Value: {marks.Values[0]}");

            Console.WriteLine("\n--- Check if score 500 exists ---");
            Console.WriteLine(marks[500]);

            //Safely get the player with score 999
            Console.WriteLine("\n--- Check safely if score 999 exists ---");
            if (marks.ContainsKey(999))
                Console.WriteLine(marks[999]);
            else
                Console.WriteLine("Score 999 Not Found");

            //Remove the player with score 200 and print the updated list
            marks.Remove(200);
            Console.WriteLine("\n--- Updated Entries ---");
            foreach (var it in marks)
            {
                Console.WriteLine($"{it.Key} , {it.Value}");
            }

            #endregion
            #region Exercise3
            //Create a Collection  with 4 contacts
            Dictionary<string, string> phoneBook = new Dictionary<string, string>() {
            {"Salma", "123-456"}, {"Eman", "789-012"}, {"Omar", "101-789"}, {"Yasmin", "121-654"}
            };

            //Add a new contact using [] syntax
            phoneBook["Huda"] = "145-984";

            Console.WriteLine("\nTry adding a duplicate using .Add()");
            try
            {
                phoneBook.Add("Salma", "123-456");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nTry adding a duplicate using .TryAdd()");
            bool can = phoneBook.TryAdd("Salma", "123-456");
            Console.WriteLine($"Is added Successfully? {can}");

            Console.WriteLine("\nSearch for a contact that doesn’t exist");
            Console.WriteLine(phoneBook.ContainsKey("Sama"));

            Console.WriteLine("\nGet a contact with a fallback of Not Found");
            if (phoneBook.TryGetValue("123-456", out string? name))
                Console.WriteLine($"Found: {name}");
            else
                Console.WriteLine("Not found");

            Console.WriteLine("\nPrint all Keys then all Values");
            foreach (var it in phoneBook.Keys)
            {
                Console.Write($"{it} ");
            }
            foreach (var it in phoneBook.Values)
            {
                Console.Write($"{it} ");
            }
            #endregion
            #region Exercise4
            //01
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //02
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            //03
            Console.WriteLine("\nhow many are actually stored?");
            Console.WriteLine(emails.Count);
            //only two because the OrdinalIgnoreCase let all the characters case-insensitive

            //04
            HashSet<int> setA = [1, 2, 3, 4, 5];
            HashSet<int> setB = [4, 5, 6, 7, 8];

            HashSet<int> union = new(setA);
            union.UnionWith(setB);
            Console.WriteLine("\nA union B");
            foreach (var it in union) Console.Write($"{it} ");

            HashSet<int> intersect = new(setA);
            intersect.IntersectWith(setB);
            Console.WriteLine("\nA intersect B");
            foreach (var it in intersect) Console.Write($"{it} ");

            HashSet<int> except = new(setA);
            except.ExceptWith(setB);
            Console.WriteLine("\nA except B");
            foreach (var it in except) Console.Write($"{it} ");

            var newSet = new HashSet<int> { 3, 4 };
            Console.WriteLine($"IsSubsetOf A: {newSet.IsSubsetOf(setA)}");
            #endregion
            #region Exercise5
            //01
            Queue<string> printer = new();
            printer.Enqueue("Report.pdf");
            printer.Enqueue("Invoice.pdf");
            printer.Enqueue("Letter.docx");
            printer.Enqueue("Resume.pdf");
            printer.Enqueue("Photo.jpg");

            Console.WriteLine("\n the queue contents");
            foreach (var it in printer) Console.Write($"{it} ");
            Console.WriteLine();

            Console.WriteLine("Queue Count");
            Console.WriteLine(printer.Count);

            //02
            Console.WriteLine($"Next to print: {printer.Peek()}");

            //03
            while (printer.Count > 0)
            {
                Console.WriteLine($"Printing: {printer.Dequeue()}");
            }

            //04
            bool canDeq = printer.TryDequeue(out string x);
            Console.WriteLine($"Could dequeue from empty? {canDeq}");////Safe Operations
            #endregion
            #region Exercise6
            Stack<string> browsehistory = new();
            browsehistory.Push("google.com");
            browsehistory.Push("github.com");
            browsehistory.Push("stackoverflow.com");
            browsehistory.Push("youtube.com");
            browsehistory.Push("claude.ai");

            //02
            Console.WriteLine($"Current Page: {browsehistory.Peek()}");

            //03
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Leaving: {browsehistory.Pop()}");
            }

            //04
            Console.WriteLine($"New Current Page: {browsehistory.Peek()}");

            //05
            browsehistory.Clear();
            bool canPop = browsehistory.TryPop(out string page);
            Console.WriteLine($"Could pop from empty? {canPop}"); // Returns false without an error.
            #endregion
        }

    }
}