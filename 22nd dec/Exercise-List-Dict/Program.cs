//EX1

List<string> names = new List<string>
    {
        "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
    };

names.AddRange(new[] {"Ram", "Shyam" });
names.Insert(2, "Abhi");
names.Remove("Arjun");
names[1] = "Anjali";
Console.WriteLine(names.Contains("Sneha"));
names.Sort();
foreach(string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine(names.Count());

//EX2

Dictionary<string, int> dict = new Dictionary<string, int>();

dict.Add("Laptop", 55000);
dict.Add("Mouse", 800);
dict.Add("Keyboard", 1500);
dict.Add("Monitor", 12000);
dict.Add("Headphones", 2500);

dict.Add("Webcam", 3000);
dict["Laptop"] = 52000;
dict.Remove("Mouse");
Console.WriteLine(dict["Monitor"]);
Console.WriteLine(dict.ContainsKey("Printer"));
Console.WriteLine(dict.TryAdd("Keyboard", 52000));
if (dict.TryGetValue("Printer", out int val))
{
    Console.WriteLine($"Printer value is: {val}");
}
else
{
    Console.WriteLine("Key not found.");
}
foreach(var i in dict)
{
    Console.WriteLine($"{i.Key} : {i.Value}");
}
Console.WriteLine(dict.Count());

//EX3

Dictionary<string, List<string>> d = new Dictionary<string, List<string>>();
d.Add("IT", new List<string>{"Rahul", "Priya", "Arjun"});
d.Add("HR", new List<string> { "Sneha", "Kiran" });
d.Add("Finance", new List<string> { "Amit", "Neha" });
d["IT"].Add("Abhi");
d["HR"].Remove("Kiran");
d.Add("Marketing", new List<string> { "Mohan", "Rohan" });
foreach(string name in d["IT"])
{
    Console.WriteLine(name);
}
foreach(var i in d)
{
    Console.WriteLine($"{i.Key} : {i.Value.Count()}");
}

foreach(var i in d)
{
    Console.WriteLine(i.Key);
    foreach(string s in i.Value)
    {
        Console.WriteLine(s);
    }
    Console.WriteLine();
}



