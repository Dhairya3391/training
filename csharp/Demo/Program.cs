// This is a small console app covering what I learned 10/8 to 13/8.
// Each topic has its own folder and namespace, and each Run method
// below runs in the order I learned them.
// .NET Framework versus .NET Core is notes only (see ../NOTES.md),
// namespaces show themselves in the folder structure, for example
// Oop/Abstraction is namespace AppraisalPortal.Training.Oop.Abstraction.
// Original Author: dhairya
//
// run with: dotnet run --project csharp/Demo

using AppraisalPortal.Training.AccessModifiers;
using AppraisalPortal.Training.Properties;
using AppraisalPortal.Training.Enums;
using AppraisalPortal.Training.Oop.Abstraction;
using AppraisalPortal.Training.Oop.Interfaces;
using AppraisalPortal.Training.Oop.Encapsulation;
using AppraisalPortal.Training.DataTables;
using AppraisalPortal.Training.CoreHelpers;
using AppraisalPortal.Training.Advanced;
using AppraisalPortal.Training.CompleteDemo;

AccessModifiersDemo.Run();
GetSetDemo.Run();
EnumDemo.Run();
AbstractionDemo.Run();
InterfaceDemo.Run();
EncapsulationDemo.Run();
DataTableDemo.Run();
DataViewDemo.Run();
DateStringMathDemo.Run();
FileOpsDemo.Run();
GenericsDemo.Run();
FileSystemDemo.Run();
FileStreamDemo.Run();
SerializationDemo.Run();
BaseLibraryDemo.Run();
LambdaDemo.Run();
ExtensionMethodsDemo.Run();
LinqDemo.Run();
OrmDemo.Run();
SecurityDemo.Run();
DynamicDemo.Run();
DatabaseDemo.Run();
RolePermissionDemo.Run();
CompleteDemo.Run();
