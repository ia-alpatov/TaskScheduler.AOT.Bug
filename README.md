# TaskScheduler.AOT.Bug
TaskScheduler AOT publishing bug

Possible solution is rewrite from ComImport to [ComWrappers](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/comwrappers-source-generation)

<img width="1718" height="729" alt="publishing options" src="https://github.com/user-attachments/assets/ae41a286-627a-4b29-ab16-14cd6e6ecd6c" />


    Unhandled exception. System.TypeInitializationException: A type initializer threw an exception. To determine which type, inspect the InnerException's StackTrace property.
     ---> System.InvalidProgramException: Common Language Runtime detected an invalid program. The body of method 'Void Microsoft.Win32.TaskScheduler.V2Interop.TaskSchedulerClass..ctor()' is invalid.
       at Internal.Runtime.TypeLoaderExceptionHelper.CreateInvalidProgramException(ExceptionStringID, String) + 0x40
       at Microsoft.Win32.TaskScheduler.V2Interop.TaskSchedulerClass..ctor() + 0x15
       at Microsoft.Win32.TaskScheduler.TaskService.Connect() + 0x150
       at Microsoft.Win32.TaskScheduler.TaskService.get_Instance() + 0x63
       at Microsoft.Win32.TaskScheduler.TaskService..cctor() + 0xc0
       at System.Runtime.CompilerServices.ClassConstructorRunner.EnsureClassConstructorRun(StaticClassConstructionContext*) + 0xba
       --- End of inner exception stack trace ---
       at System.Runtime.CompilerServices.ClassConstructorRunner.EnsureClassConstructorRun(StaticClassConstructionContext*) + 0x13c
       at System.Runtime.CompilerServices.ClassConstructorRunner.CheckStaticClassConstructionReturnGCStaticBase(StaticClassConstructionContext*, Object) + 0xd
       at Microsoft.Win32.TaskScheduler.TaskService.get_Instance() + 0xcd
       at Program.<Main>$(String[] args) + 0xf
