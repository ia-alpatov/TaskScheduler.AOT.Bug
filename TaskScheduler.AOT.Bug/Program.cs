

using Microsoft.Win32.TaskScheduler;

TaskService.Instance.AddTask("Test", QuickTriggerType.TaskRegistration, "myprogram.exe", "-a arg");