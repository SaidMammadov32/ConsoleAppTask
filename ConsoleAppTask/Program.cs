using Models;

Employee employee = new Employee("Said", true, 5000);
Assistant assistant = new Assistant();
assistant.GetFeedBack(employee);
Console.WriteLine(employee.Salary);