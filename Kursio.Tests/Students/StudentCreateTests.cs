using Alba;
using JasperFx.CommandLine;
using Kursio.Api;
using Kursio.Api.Contracts.Students;
using Kursio.Api.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Kursio.Tests.Students;

public class StudentCreateTests
{
    public StudentCreateTests()
    {
        JasperFxEnvironment.AutoStartHost = true;
    }

    [Fact]
    public async Task StudentCreateShouldThrowWhenFullNameIsEmpty()
    {
        await using var host = await AlbaHost.For<Program>();

        var result = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest(""), null);
            x.StatusCodeShouldBe(StatusCodes.Status400BadRequest);
        });
        
        var problemDetails = await result.ReadAsJsonAsync<ProblemDetails>();
        
        problemDetails.GetError("fullName").ShouldBe("REQUIRED");
    }
    
    [Fact]
    public async Task StudentCreateShouldThrowWhenFullNameIsLong()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var result = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest(new string('x', 129)), null);
            x.StatusCodeShouldBe(StatusCodes.Status400BadRequest);
        });
        
        var problemDetails = await result.ReadAsJsonAsync<ProblemDetails>();
        
        problemDetails.GetError("fullName").ShouldBe("MAXLENGTH,128");
    }
    
    [Fact]
    public async Task StudentCreateShouldWork()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var result = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır"), null);
        });

        var student = await result.ReadAsJsonAsync<StudentResponse>();
        
        student.FullName.ShouldBe("Deniz Satır");
        student.Id.ShouldNotBe(Guid.Empty);
    }
}