using Alba;
using JasperFx.CommandLine;
using Kursio.Api;
using Kursio.Api.Contracts.Common;
using Kursio.Api.Contracts.Students;
using Shouldly;

namespace Kursio.Tests.Students;

public class StudentDeleteTests
{
    public StudentDeleteTests()
    {
        JasperFxEnvironment.AutoStartHost = true;
    }
    
    [Fact]
    public async Task StudentDeleteShouldReturnZeroWhenAllStudentIdsWrong()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var result = await host.Scenario(x =>
        {
            x.Delete.Url($"/students?studentIds={Guid.NewGuid()},{Guid.NewGuid()}");
        });
        
        var response = await result.ReadAsJsonAsync<DeleteResponse>();

        response.Count.ShouldBe(0);
    }
    
    [Fact]
    public async Task StudentDeleteShouldReturnOneWhenOnlyOneStudentIdCorrect()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var createResult = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır1"), null);
        });
        
        var student = await createResult.ReadAsJsonAsync<StudentResponse>();
        
        var result = await host.Scenario(x =>
        {
            x.Delete.Url($"/students")
                .QueryString("studentIds", Guid.NewGuid().ToString())
                .QueryString("studentIds", student.Id.ToString());;
        });
        
        var response = await result.ReadAsJsonAsync<DeleteResponse>();

        response.Count.ShouldBe(1);
    }
    
    [Fact]
    public async Task StudentDeleteShouldReturnOneWhenAllStudentIdsCorrect()
    {
        await using var host = await AlbaHost.For<Program>();
        
        var createResult1 = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır1"), null);
        });
        
        var createResult2 = await host.Scenario(x =>
        {
            x.Post.Url("/students");
            x.WriteJson(new CreateStudentRequest("Deniz Satır2"), null);
        });
        
        var student1 = await createResult1.ReadAsJsonAsync<StudentResponse>();
        var student2 = await createResult2.ReadAsJsonAsync<StudentResponse>();
        
        var result = await host.Scenario(x =>
        {
            x.Delete.Url($"/students")
                .QueryString("studentIds", student1.Id.ToString())
                .QueryString("studentIds", student2.Id.ToString());;
        });
        
        var response = await result.ReadAsJsonAsync<DeleteResponse>();

        response.Count.ShouldBe(2);
    }
}