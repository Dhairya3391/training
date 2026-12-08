// Module: OWIN startup
// Purpose: JWT bearer authentication + Web API 2 pipeline for the IIS-hosted demo.
// Description: the ASP.NET Core Program.cs becomes this single OWIN entry point:
//              [DB seed] -> [JWT authentication] -> [Web API dispatcher].
//              Discovered via the OwinStartup assembly attribute in AssemblyInfo.cs.
//              There is deliberately no Global.asax - Startup.cs owns all startup work.
// Original Author: dhairya

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Web.Http;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Jwt;
using Owin;

namespace AppraisalPortal.Api
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Create the demo tables and seed users/contributions once on startup.
            // This used to live in Global.asax.Application_Start; the OWIN startup
            // class is now the single bootstrapping point for the whole demo.
            var repository = new PortalRepository();
            repository.Initialize();

            // Keep raw JWT claim names ("sub", "employeeId", "role") instead of the
            // long WS-Federation URIs, exactly like MapInboundClaims = false in Core.
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            var config = new HttpConfiguration();
            WebApiConfig.Register(config);

            app.UseJwtBearerAuthentication(new JwtBearerAuthenticationOptions
            {
                AuthenticationMode = AuthenticationMode.Active,
                TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = JwtTokenService.Issuer,
                    ValidateAudience = true,
                    ValidAudience = JwtTokenService.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTokenService.Secret)),
                    NameClaimType = "sub",
                    RoleClaimType = JwtTokenService.RoleClaimType,
                    ClockSkew = TimeSpan.FromMinutes(5)
                }
            });

            app.UseWebApi(config);
        }
    }
}
