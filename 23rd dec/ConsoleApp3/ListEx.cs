using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class ListEx
    {
        public void AddProduct(Product prod, List<Product> ls)
        {
            bool f = false;
            foreach (Product p in ls)
            {
                if (p.Id == prod.Id)
                {
                    f = !f;
                    break;
                }
            }
            if (f)
            {
                Console.WriteLine("Id already exists");
            }
            else
            {
                ls.Add(prod);
                Console.WriteLine("Added new product");
            }
        }

        public void SearchProduct(int id, List<Product> ls)
        {
            bool f = false;
            foreach (Product p in ls)
            {
                if (p.Id == id)
                {
                    Console.WriteLine(p);
                    f = true;
                    break;
                }
            }
            if (!f)
            {
                Console.WriteLine($"Product with id : {id} doesn't exist");
            }
        }

        public void UpdateQuantity(int id, int q, List<Product> ls)
        {
            foreach (Product p in ls)
            {
                if (p.Id == id)
                {
                    p.Quantity += q;
                    Console.WriteLine($"Updated quantity of prod: {id} to {p.Quantity}");
                    return;
                }
            }
            Console.WriteLine("Couldn't update quantity because product doesn't exist.");
        }

        public void RemoveProduct(int id, List<Product> ls)
        {
            foreach (Product p in ls)
            {
                if (p.Id == id)
                {
                    ls.Remove(p);
                    Console.WriteLine("Product removed.");
                    return;
                }
            }
            Console.WriteLine("Product doesn't exist.");
        }

        public void QuantityBelow5(List<Product> ls)
        {
            foreach (Product p in ls)
            {
                if (p.Quantity < 5)
                {
                    Console.WriteLine(p);
                }
            }
        }
        public void TtlInventoryVal(List<Product> ls)
        {
            int val = 0;
            foreach (Product p in ls)
            {
                val += p.Quantity * p.Price;
            }
            Console.WriteLine($"Total Inventory value is : {val}");
        }

        public void MostExpensive(List<Product> ls)
        {
            int mx = 0;
            Product mvp = ls[0];
            foreach (Product p in ls)
            {
                if (p.Price > mx)
                {
                    mx = p.Price;
                    mvp = p;
                }
            }
            Console.WriteLine($"The most expensive product is: {mvp}");
        }

        //EX2

        public void AddDept(string dept, Dictionary<string, List<Employee>> dict)
        {
            if (dict.ContainsKey(dept))
            {
                Console.WriteLine($"{dept} already exists");
                return;
            }
            dict.Add(dept, new List<Employee>());
            Console.WriteLine($"Department: {dept} Added");
        }

        public void AddEmpToDept(List<Employee> ls, string dept, Dictionary<string, List<Employee>> dict)
        {
            if (dict.ContainsKey(dept))
            {
                dict[dept] = ls;
                Console.WriteLine($"Added {ls} to {dept}");
                return;
            }
            Console.WriteLine($"{dept} doesn't exist");
        }

        public void SearchEmp(int id, Dictionary<string, List<Employee>> dict)
        {
            foreach (var d in dict)
            {
                foreach (Employee e in d.Value)
                {
                    if (e.Id == id)
                    {
                        Console.WriteLine(e);
                        return;
                    }
                }
            }
            Console.WriteLine($"Employee with id: {id} doesn't exist.");
        }

        public void TransferEmployee(int id, string fromDept, string toDept, Dictionary<string, List<Employee>> dict)
        {
            if (!dict.ContainsKey(fromDept) || !dict.ContainsKey(toDept))
            {
                Console.WriteLine("One or both departments do not exist.");
                return;
            }
            Employee emp = null;
            foreach (Employee e in dict[fromDept])
            {
                if (e.Id == id)
                {
                    emp = e;
                    break;
                }
            }

            if (emp != null)
            {
                dict[fromDept].Remove(emp);
                dict[toDept].Add(emp);
                Console.WriteLine($"Transferred {emp.Name} from {fromDept} to {toDept}.");
            }
            else
            {
                Console.WriteLine($"Employee ID {id} not found in {fromDept}.");
            }
        }

        public void CountEachDept(Dictionary<string, List<Employee>> dict)
        {
            foreach (var d in dict)
            {
                Console.WriteLine($"{d.Key} - {d.Value.Count()}");
            }
        }

        public void HighestCount(Dictionary<string, List<Employee>> dict)
        {
            int mx = 0;
            string mxdept = "";
            foreach (var d in dict)
            {
                if (d.Value.Count() > mx)
                {
                    mx = d.Value.Count();
                    mxdept = d.Key;
                }
            }
            Console.WriteLine($"Max count dept - {mxdept}");
        }

        public void TtlEmps(Dictionary<string, List<Employee>> dict)
        {
            int ttl = 0;
            foreach (var d in dict)
            {
                ttl += d.Value.Count();
            }
            Console.WriteLine($"Total emp count - {ttl}");
        }

        //EX3

        public void ProcessTicket(Queue<Ticket> pending, Stack<Ticket> resolved)
        {
            if (pending.Count > 0)
            {
                Ticket curr = pending.Dequeue();
                curr.Status = "Resolved";
                resolved.Push(curr);
                Console.WriteLine($"Processed: {curr}");
            }
        }

        //EX4

        public void RegisterParticipant(Dictionary<string, HashSet<string>> courses, string course, string participant)
        {
            if(courses.ContainsKey(course))
            {
                if(courses[course].Add(participant))
                {
                    Console.WriteLine($"Registered {participant} for {course}.");
                }
                else
                {
                    Console.WriteLine($"{participant} is already registered for {course}.");
                }
            }
        }
    }
}
