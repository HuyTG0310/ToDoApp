
public class ToDoApp
{
    public List<Task> toDoList;

    public ToDoApp()
    {
        toDoList = new List<Task>();
    }


    //hàm thêm công việc
    public void addTask()
    {
        toDoList.Add(new Task(getTaskCodeFromInput(), getTaskNameFromInput("Task name: "), false));
    }


    //hàm hiển thị danh sách công việc
    public void displayTask(List<Task> list)
    {
        Console.WriteLine($"ID  Name                  Status    ");
        Console.WriteLine($@"-----------------------------------");
        foreach (Task t in list)
        {
            Console.WriteLine($"{t.toString()}");
        }
    }

    //hàm update tên công việc
    public void updateTask()
    {
        toDoList[findIndexByTaskCode("Enter code task need to update: ")].taskName = getTaskNameFromInput("Enter new task name");
    }

    //hàm xóa công việc theo mã code
    public void deleteTask()
    {
        toDoList.RemoveAt(findIndexByTaskCode("Enter code task need to delete: "));
    }


    public void tickFinishTask()
    {
        toDoList[findIndexByTaskCode("Enter code task you finished: ")].status = true;
        Console.WriteLine($@"Congrats you have finished task");
        displayTask(toDoList);
    }

    public void findTasksByName()
    {
        while (true)
        {
            Console.Write($@"Enter task name you want to find: ");

            string name = Console.ReadLine().ToLower();

            List<Task> list = toDoList.FindAll((a) => a.taskName.ToLower().Contains(name));

            //method findAll nếu tìm ko thấy sẽ là list rỗng (length = 0) chứ ko phải là null

            if (list.Count != 0)
            {
                Console.WriteLine($@"Task information below: ");
                displayTask(list);
                break;
            }
            else
            {
                Console.WriteLine($@"Can not find out tasks with name '{name}', try again!");
            }

        }
    }


    //tìm theo tên là list vì có thể có nhiều tên trùng nhau, tăng khoảng cách ô để tên

    //hàm nhận và xử lý mã công việc từ input khi tạo task
    public int getTaskCodeFromInput()
    {
        int code;
        while (true)
        {
            Console.Write($@"Task code: ");
            try
            {
                code = Convert.ToInt32(Console.ReadLine());
                if (isValidCode(code))
                {
                    return code;
                }
                else
                {
                    Console.WriteLine($@"Task code must be greater than 0 or different from existing ones");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($@"Please enter a positive integer!");
            }
        }
    }

    //hàm kiểm tra có phải là mã công việc thỏa mãn ko
    public bool isValidCode(int code)
    {
        //nếu code âm hoặc bằng 0
        if (code <= 0)
        {
            return false;
        }

        //nếu code đã tồn tại trong to do list rồi
        if (toDoList.Find((a) => a.taskCode == code) != null)
        {
            return false;
        }

        return true;
    }


    //hàm nhận vào tên cho công việc
    public string getTaskNameFromInput(string prompt)
    {

        while (true)
        {
            Console.Write($@"{prompt}");
            string name = Console.ReadLine().Trim();

            if (name.Length == 0)
            {
                Console.WriteLine($@"Task name can not be empty!");
            }
            else
            {
                return name;
            }
        }

    }


    //method lấy ra index của task theo mã công việc (phục vụ cho update, delete)
    public int findIndexByTaskCode(string prompt)
    {
        while (true)
        {
            Console.Write($@"{prompt}");
            try
            {
                int code = Convert.ToInt32(Console.ReadLine());

                int index = toDoList.FindIndex((a) => a.taskCode == code);

                if (index != -1)
                {
                    return index;
                }
                else
                {
                    Console.WriteLine($@"Can not find out task with code {code}, try again!");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($@"Please enter a number");
            }

        }
    }

    public void sortAndDisplayTaskNotFinished()
    {
        List<Task> notFinishedList = toDoList.FindAll((a) => a.status == false);

        while (true)
        {
            Console.Write($@"You want to sort by (c: code, n: name): ");
            string type = Console.ReadLine().ToLower();
            if (type.Equals("c"))
            {
                notFinishedList.Sort((a, b) => a.taskCode.CompareTo(b.taskCode));
                break;
            }
            else if (type.Equals("n"))
            {
                notFinishedList.Sort((a, b) => a.taskName.CompareTo(b.taskName));
                break;
            }
            else
            {
                Console.WriteLine($@"Please enter 'c' or 'n' for sorting!");
            }
        }

        displayTask(notFinishedList);

    }


    public void run()
    {
        while (true)
        {

            Console.WriteLine($@"----------------- To Do Console App -----------------");
            Console.WriteLine($@"1. Add new task");
            Console.WriteLine($@"2. Display task list");
            Console.WriteLine($@"3. Update task (only name)");
            Console.WriteLine($@"4. Delete task (by code)");
            Console.WriteLine($@"5. Find task (by name)");
            Console.WriteLine($@"6. Tick finish (by code)");
            Console.WriteLine($@"7. Sort and display task not finished");
            Console.WriteLine($@"0. Exit");

            int choice;
            try
            {
                Console.Write($@"Your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

            }
            catch (Exception e)
            {
                Console.WriteLine($@"Please enter a number from 0-7");
                continue;
            }


            switch (choice)
            {
                case 1:
                    addTask();
                    break;
                case 2:
                    displayTask(toDoList);
                    break;
                case 3:
                    updateTask();
                    break;
                case 4:
                    deleteTask();
                    break;

                case 5:
                    findTasksByName();
                    break;

                case 6:
                    tickFinishTask();
                    break;

                case 7:
                    sortAndDisplayTaskNotFinished();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine($@"Please enter a number from 0-7");
                    break;

            }
        }
    }

}



