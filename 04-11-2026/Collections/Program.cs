namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<int> numbers=new List<int>();
            //numbers.Add(78);
            //Console.WriteLine("kapasite: " + numbers.Capacity);
            //Console.WriteLine(numbers.Count);

            //numbers.Add(89);
            //numbers.Add(99);
            //numbers.Add(95);
            //numbers.Insert(1, 100);
            //Console.WriteLine("kapasite: " + numbers.Capacity);
            //numbers.AddRange(5,6,9,7);
            //numbers.Sort();
            //Console.WriteLine(string.Join(", ", numbers));
            //Console.WriteLine(numbers.Count);
            //Console.WriteLine(numbers.IndexOf(5));
            //Console.WriteLine(numbers.Remove(55));
            //numbers.Reverse();

            //Console.WriteLine(string.Join(", ", numbers));
            //numbers.RemoveAt(5);
            //numbers.RemoveAll(n => n > 90);
            //Console.WriteLine(numbers.Capacity);
            //numbers.Clear();

            //Console.WriteLine(string.Join(", ", numbers));
            //Console.WriteLine(numbers.Count);

            //Dictionary<string,string> dictionary = new Dictionary<string, string>();

            //dictionary.Add("book", "kitap");
            //dictionary.Add("books", "kitaplar");

            //dictionary["bookssss"] = "yeni kitap";
            //dictionary.Add("table", "masa");
            //dictionary.Add("computer", "bilgisayar");
            //dictionary.Add("computer1", "bilgisayar");
            //Console.WriteLine(dictionary.Count);
            //Console.WriteLine(dictionary["book"]);
            //Console.WriteLine(dictionary.TryGetValue("booksssss", out string bookTranslation));
            //Console.WriteLine(bookTranslation);

            //Console.WriteLine(dictionary.ContainsKey("book"));
            //foreach(var item in dictionary)
            //{
            //    Console.WriteLine(item.Key + " - " + item.Value);
            //}
            //foreach(KeyValuePair<string, string> item in dictionary)
            //{
            //    Console.WriteLine(item.Key + " - " + item.Value);
            //}


            //dictionary.Remove("bilgisayar");
            //Console.WriteLine(dictionary.Count);



            //UserMenagement.Start();

            //HashSet<string> names = new HashSet<string>();
            //names.Add("Ahmet");
            //names.Add("Ayşe");
            //names.Add("Mehmet");
            //names.Add("Mehmet");
            //names.Add("Mehmet");
            //names.Add("Mehmet");
            //Console.WriteLine(names.Count);
            //Console.WriteLine(names.Contains("Ahmet"));
            //HashSet<int> kume1 = new HashSet<int>() { 1, 2, 3, 4, 5 };
            //HashSet<int> kume2 = new HashSet<int>() { 1, 5, 9, 6, 7, 8 };
            //Console.WriteLine(string.Join(", ", kume1));
            //Console.WriteLine(string.Join(", ", kume2));
            //HashSet<int> birlesim = new HashSet<int>(kume2);
            //HashSet<int> kesisim = new HashSet<int>(kume2);
            //HashSet<int> fark = new HashSet<int>(kume1);
            //birlesim.UnionWith(kume1);
            //kesisim.IntersectWith(kume1);
            //fark.ExceptWith(kume2);
            //Console.WriteLine(string.Join(", ", birlesim));
            //Console.WriteLine(string.Join(", ", kesisim));
            //Console.WriteLine(string.Join(", ", fark));

            //Queue<string> queue = new Queue<string>();
            //queue.Enqueue("Ahmet");
            //queue.Enqueue("Ahmet1");
            //queue.Enqueue("Ahmet2");
            //queue.Enqueue("Ahmet3");
            //queue.Enqueue("Ahmet4");
            //queue.Enqueue("Ahmet5");

            //while (queue.Count > 0)
            //{
            //    Console.WriteLine(queue.Dequeue());
            //}

            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Peek());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Dequeue());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Dequeue());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Dequeue());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Dequeue());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Dequeue());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Dequeue());
            //Console.WriteLine(queue.Count);
            //Console.WriteLine(queue.Peek());


            Stack<string> stack = new Stack<string>();
            stack.Push("Ahmet");
            stack.Push("Ayşe");
            stack.Push("Mehmet");
            stack.Push("Zeynep");
            stack.Push("Elif");

            Console.WriteLine(stack.Peek());
            Console.WriteLine(stack.Peek());
            Console.WriteLine(stack.Peek());
            Console.WriteLine(stack.Peek());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());

            // (a+b


        }
    }
}
