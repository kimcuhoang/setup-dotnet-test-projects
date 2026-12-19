global using System.Net;
global using System.Text.Json;
global using System;
global using System.Linq;
global using System.Collections.Generic;
global using System.Threading;
global using System.Threading.Tasks;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.DependencyInjection;
global using Bogus;
global using Shouldly;
global using Xunit;
global using Xunit.v3;
global using DNP.ThisIsAMainService.Tests.Setup;

global using DNP.ThisIsAMainService.Common.SliceEndpoints;

global using PersonDomain = DNP.ThisIsAMainService.Domain.People.Person;

using DNP.ThisIsAMainService.Tests;
[assembly: CollectionBehavior<AutoBucketCollectionFactory>()]