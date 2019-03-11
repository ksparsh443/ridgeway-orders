# Ridgeway Orders

Order management for Ridgeway Freight: customers place shipping orders, dispatch staff price and confirm them, finance
gets a nightly invoice file.

**This is a sample legacy application for assessment demos. It is insecure on purpose. Never deploy it.**

## How it runs today (three tiers, three servers)

| Tier | Project | Server | Stack |
|---|---|---|---|
| Presentation | `src/Ridgeway.Web` | `RW-WEB-01` (IIS 8.5, Windows Server 2012 R2) | ASP.NET MVC 5, .NET Framework 4.6.1 |
| Business | `src/Ridgeway.Services` | `RW-APP-01` (IIS 8.5, Windows Server 2012 R2) | ASP.NET Web API 2, .NET Framework 4.6.1 |
| Data | `src/Ridgeway.Data`, `database/` | `RW-SQL-01` | SQL Server 2012, ADO.NET, stored procedures |

- The web tier calls the business tier over HTTP on the internal network (`http://rw-app-01:8081`).
- The business tier is the only one that talks to SQL Server.
- Sessions are kept in the IIS worker process; the load balancer pins each user to one web server.
- Shipping documents are uploaded to `D:\RidgewayData\Documents` on the web server.
- A timer inside the business tier writes the invoice file to `\\rw-files\finance\invoices` every night.
- Releases are copied to the servers by hand from a developer's machine.
