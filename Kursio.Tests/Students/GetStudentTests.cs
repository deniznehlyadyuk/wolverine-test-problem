using Alba;
using JasperFx.CommandLine;
using Kursio.Api;
using Kursio.Api.Contracts.Students;
using Microsoft.AspNetCore.Http;
using Shouldly;

namespace Kursio.Tests.Students;

public class GetStudentTests
{
    public GetStudentTests()
    {
        JasperFxEnvironment.AutoStartHost = true;
    }
    
    [Fact]
    public async Task GetStudentShouldThrowWhenStudentNotExists()
    {
        await using var host = await AlbaHost.For<Program>();
        
        await host.Scenario(x =>
        {
            x.Get.Url($"/students/{Guid.NewGuid()}");
            x.StatusCodeShouldBe(StatusCodes.Status404NotFound);
        });
    }
    
    [Fact]
    public async Task GetStudentShouldWork()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var createResult = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır"), null);
        });
        
        var student = await createResult.ReadAsJsonAsync<StudentResponse>();
        
        var result = await host.Scenario(x =>
        {
            x.Get.Url($"/students/{student.Id}");
        });
        
        var returnedStudent = await result.ReadAsJsonAsync<StudentResponse>();
        
        returnedStudent.FullName.ShouldBe(student.FullName);
        returnedStudent.Id.ShouldBe(student.Id);
    }
}