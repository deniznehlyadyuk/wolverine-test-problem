using Alba;
using JasperFx.CommandLine;
using Kursio.Api;
using Kursio.Api.Contracts.Students;
using Kursio.Api.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Kursio.Tests.Students;

public class StudentUpdateTests
{
    public StudentUpdateTests()
    {
        JasperFxEnvironment.AutoStartHost = true;    
    }
    
    [Fact]
    public async Task StudentUpdateShouldThrowWhenStudentNotExists()
    {
        await using var host = await AlbaHost.For<Program>();
        
        await host.Scenario(x =>
        {
            x.Put.Url($"/students/{Guid.NewGuid()}");
            x.WriteJson(new UpdateStudentRequest("Deniz Satır"), null);
            x.StatusCodeShouldBe(StatusCodes.Status404NotFound);
        });
    }
    
    [Fact]
    public async Task StudentUpdateShouldThrowWhenFullNameIsEmpty()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var createResult = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır"), null);
        });

        var student = await createResult.ReadAsJsonAsync<StudentResponse>();
        
        var updateResult = await host.Scenario(x =>
        {
            x.Put.Url($"/students/{student.Id}");
            x.WriteJson(new UpdateStudentRequest(""), null);
            x.StatusCodeShouldBe(StatusCodes.Status400BadRequest);
        });
        
        var problemDetails = await updateResult.ReadAsJsonAsync<ProblemDetails>();
        
        problemDetails.GetError("fullName").ShouldBe("REQUIRED");
    }
    
    [Fact]
    public async Task StudentUpdateShouldThrowWhenFullNameIsLong()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var createResult = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır"), null);
        });

        var student = await createResult.ReadAsJsonAsync<StudentResponse>();
        
        var updateResult = await host.Scenario(x =>
        {
            x.Put.Url($"/students/{student.Id}");
            x.WriteJson(new UpdateStudentRequest(new string('x', 129)), null);
            x.StatusCodeShouldBe(StatusCodes.Status400BadRequest);
        });
        
        var problemDetails = await updateResult.ReadAsJsonAsync<ProblemDetails>();
        
        problemDetails.GetError("fullName").ShouldBe("MAXLENGTH,128");
    }
    
    [Fact]
    public async Task StudentUpdateShouldWork()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var createResult = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır"), null);
        });

        var student = await createResult.ReadAsJsonAsync<StudentResponse>();
        
        var updateResult = await host.Scenario(x =>
        {
            x.Put.Url($"/students/{student.Id}");
            x.WriteJson(new UpdateStudentRequest("Deniz Satır2"), null);
        });
        
        var updatedStudent = await updateResult.ReadAsJsonAsync<StudentResponse>();
        
        updatedStudent.FullName.ShouldBe("Deniz Satır2");
        updatedStudent.Id.ShouldBe(student.Id);
    }
}