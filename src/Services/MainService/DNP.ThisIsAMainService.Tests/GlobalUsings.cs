global using System.Net;
global using System.Text.Json;

global using Bogus;

global using DNP.ThisIsAMainService.Tests.Setup;

global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.DependencyInjection;

global using Shouldly;

global using Xunit.v3;

global using PersonDomain = DNP.ThisIsAMainService.Domain.People.Person;

using DNP.ThisIsAMainService.Tests;
[assembly: AssemblyFixture(typeof(TestAssemblyFixture))]
[assembly: CollectionBehavior<AutoBucketCollectionFactory>()]