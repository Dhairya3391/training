// Module: Demo (console app)
// Purpose: small runnable project covering what I did 10/8-13/8
// Description: each topic gets its own folder/namespace, Run() from each
//   one gets called below in the order I actually learned them
//   - .NET Framework vs .NET Core -> notes are in ../NOTES.md, nothing to
//     run for that one
//   - access modifiers   -> AccessModifiers/
//   - get/set properties -> Properties/
//   - enum                -> Enums/
//   - namespace & folder structure -> kind of showing itself here honestly,
//     each folder below is one segment of the namespace, e.g. Oop/Abstraction
//     is namespace AppraisalPortal.Training.Oop.Abstraction
//   - OOP (abstraction, interface, encapsulation) -> Oop/
// Original Author: dhairya
//
// run with: dotnet run --project csharp/Demo

using AppraisalPortal.Training.AccessModifiers;
using AppraisalPortal.Training.Properties;
using AppraisalPortal.Training.Enums;
using AppraisalPortal.Training.Oop.Abstraction;
using AppraisalPortal.Training.Oop.Interfaces;
using AppraisalPortal.Training.Oop.Encapsulation;

AccessModifiersDemo.Run();
GetSetDemo.Run();
EnumDemo.Run();
AbstractionDemo.Run();
InterfaceDemo.Run();
EncapsulationDemo.Run();
