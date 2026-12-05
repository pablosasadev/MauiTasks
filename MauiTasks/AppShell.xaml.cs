namespace MauiTasks;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("TasksPage", typeof(Views.TasksPage));
        Routing.RegisterRoute("LoginPage", typeof(Views.LoginPage));
    }
} 
