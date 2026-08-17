// small console project covering what I did 10/8-13/8:
// - .NET Framework vs .NET Core -> notes are in ../NOTES.md, nothing to
//   run for that one
// - access modifiers  -> AccessModifiers/
// - get/set properties -> Properties/
// - namespace & folder structure -> kind of showing itself here honestly,
//   each folder below is one segment of the namespace, e.g. Oop/Abstraction
//   is namespace AppraisalPortal.Training.Oop.Abstraction
// - OOP (abstraction, interface, encapsulation) -> Oop/
//
// run with: dotnet run --project csharp/Demo

using AppraisalPortal.Training.AccessModifiers;
using AppraisalPortal.Training.Properties;
using AppraisalPortal.Training.Oop.Abstraction;
using AppraisalPortal.Training.Oop.Interfaces;
using AppraisalPortal.Training.Oop.Encapsulation;

AccessModifiersDemo.Run();
GetSetDemo.Run();
AbstractionDemo.Run();
InterfaceDemo.Run();
EncapsulationDemo.Run();
