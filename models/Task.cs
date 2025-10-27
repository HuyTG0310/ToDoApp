

public class Task
{
    public int taskCode { get; set; }

    public string taskName { get; set; }

    public bool status { get; set; }


    public Task(int taskCode, string taskName, bool status)
    {
        this.taskCode = taskCode;
        this.taskName = taskName;
        this.status = status;
    }


    public string toString()
    {
        string status = this.status == true ? "done" : "not done";
        return $"{taskCode,-4}{taskName,-22}{status,-10}";
    }

}