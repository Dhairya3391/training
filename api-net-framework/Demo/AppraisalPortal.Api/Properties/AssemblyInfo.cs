using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Owin;

// Module: assembly metadata for the Web API 2 demo.
// Purpose: OWIN discovery in an IIS-hosted ASP.NET application happens through the
// OwinStartup assembly attribute (the Framework counterpart of Program.cs).

[assembly: AssemblyTitle("AppraisalPortal.Api")]
[assembly: AssemblyDescription("Appraisal Portal demo API - ASP.NET Web API 2 on .NET Framework 4.8")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("dhairya")]
[assembly: AssemblyProduct("AppraisalPortal.Api")]
[assembly: AssemblyCopyright("Copyright © dhairya 2026")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: ComVisible(false)]
[assembly: Guid("b7e1e6a9-0a1f-4d9b-9bd2-5f2c8a91d7c3")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

[assembly: OwinStartup(typeof(AppraisalPortal.Api.Startup))]
