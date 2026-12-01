// Module: Demo console entry point
// Purpose: run every training topic in the order I learned it, 10/8 to 13/8
// Description: top-level statements calling each topic's Run() once; namespaces
//   mirror the folder layout, e.g. Oop/Abstraction. Framework vs Core notes
//   live in ../NOTES.md, not here.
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

// Process flow: plain sequence, no branches. I kept the call order the same
// as my learning order so console output reads like a timeline — basics
// first, then data, helpers, advanced topics, and the end-to-end demo last.
// Each Run() is self-contained; nothing here shares state between topics.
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
